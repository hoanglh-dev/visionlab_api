import { Hono } from "hono";
import type { AppEnv } from "../lib/types";
import { fail, failJson, ok } from "../lib/result";
import {
  hashPassword,
  needsRehash,
  requireAdmin,
  requireAuth,
  signToken,
  verifyPassword,
} from "../lib/auth";

type AccountRow = {
  Id: string;
  email: string | null;
  Password: ArrayBuffer | Uint8Array | null;
  Salt: ArrayBuffer | Uint8Array | null;
  Name: string | null;
  Role: string | null;
  TokenVersion: number | null;
};

const MAX_ATTEMPTS = 10;
const WINDOW_SECONDS = 15 * 60;
const SESSION_SECONDS = 7 * 24 * 60 * 60;
const SESSION_COOKIE = "token";

const toBytes = (value: AccountRow["Password"]): Uint8Array | null => {
  if (!value) return null;
  return value instanceof Uint8Array ? value : new Uint8Array(value);
};

const nowSeconds = () => Math.floor(Date.now() / 1000);

function sessionCookie(mode: string | undefined, value: string, maxAge = SESSION_SECONDS) {
  const parts = [
    `${SESSION_COOKIE}=${value}`,
    "HttpOnly",
    "Path=/",
    "SameSite=Lax",
    `Max-Age=${maxAge}`,
  ];
  if ((mode ?? "local") === "production") parts.push("Secure", "Domain=.visionlab.ai.vn");
  return parts.join("; ");
}

async function isLockedOut(db: D1Database, key: string) {
  const row = await db
    .prepare("SELECT Count, WindowStart FROM LoginAttempt WHERE Key = ?")
    .bind(key)
    .first<{ Count: number; WindowStart: number }>();
  if (!row) return false;
  return nowSeconds() - row.WindowStart <= WINDOW_SECONDS && row.Count >= MAX_ATTEMPTS;
}

async function recordFailure(db: D1Database, key: string) {
  const now = nowSeconds();
  await db
    .prepare("DELETE FROM LoginAttempt WHERE WindowStart < ?")
    .bind(now - WINDOW_SECONDS)
    .run();
  await db
    .prepare(
      `INSERT INTO LoginAttempt (Key, Count, WindowStart) VALUES (?, 1, ?)
       ON CONFLICT(Key) DO UPDATE SET
         Count = CASE WHEN ? - WindowStart > ? THEN 1 ELSE Count + 1 END,
         WindowStart = CASE WHEN ? - WindowStart > ? THEN ? ELSE WindowStart END`,
    )
    .bind(key, now, now, WINDOW_SECONDS, now, WINDOW_SECONDS, now)
    .run();
}

async function clearFailures(db: D1Database, key: string) {
  await db.prepare("DELETE FROM LoginAttempt WHERE Key = ?").bind(key).run();
}

export const accountRoutes = new Hono<AppEnv>()
  .post("/login", async (c) => {
    const body = await c.req.json<{ email?: string; password?: string }>();
    const email = body.email?.trim().toLowerCase();
    const password = body.password ?? "";
    if (!email || !password) return c.json(fail(400, "Email and password are required"), 400);

    const attemptKey = email.toLowerCase();
    if (await isLockedOut(c.env.DB, attemptKey)) {
      return c.json(fail(429, "Too many attempts. Try again later."), 429);
    }

    const account = await c.env.DB.prepare(
      "SELECT Id, email, Password, Salt, Name, Role, TokenVersion FROM Account WHERE lower(email) = ?",
    )
      .bind(email)
      .first<AccountRow>();

    const salt = toBytes(account?.Salt ?? null) ?? new Uint8Array();
    const hash = toBytes(account?.Password ?? null);
    if (!account || !hash || !(await verifyPassword(password, salt, hash))) {
      await recordFailure(c.env.DB, attemptKey);
      return c.json(fail(401, "Invalid email or password"), 401);
    }

    await clearFailures(c.env.DB, attemptKey);

    // Upgrade old hashes on the next successful login.
    if (needsRehash(hash)) {
      try {
        const upgraded = await hashPassword(password);
        await c.env.DB.prepare("UPDATE Account SET Password = ?, Salt = ? WHERE Id = ?")
          .bind(upgraded.hash, upgraded.salt, account.Id)
          .run();
      } catch {
        // A failed upgrade must not turn a valid login into an error; retry next time.
      }
    }

    const role = account.Role ?? "Editor";
    const token = await signToken(c.env.JWT_SECRET, c.env.JWT_ISSUER, {
      userid: account.Id,
      email: account.email ?? "",
      name: account.Name ?? "",
      role,
      tokenVersion: account.TokenVersion ?? 0,
    });

    c.header("Set-Cookie", sessionCookie(c.env.SESSION_COOKIE_MODE, token));
    return c.json(
      ok(
        {
          account: {
            id: account.Id,
            email: account.email,
            name: account.Name,
            role,
          },
        },
        "Login successful",
      ),
    );
  })
  .post("/logout", (c) => {
    c.header("Set-Cookie", sessionCookie(c.env.SESSION_COOKIE_MODE, "", 0));
    return c.json(ok(null, "Logged out"));
  })
  .get("/me", requireAuth, async (c) => {
    const user = c.get("user");
    const account = await c.env.DB.prepare(
      "SELECT Id, email, Name, Role FROM Account WHERE Id = ?",
    )
      .bind(user.userid)
      .first<Pick<AccountRow, "Id" | "email" | "Name" | "Role">>();
    if (!account) return c.json(fail(404, "Account not found"), 404);

    return c.json(
      ok({
        id: account.Id,
        email: account.email,
        name: account.Name,
        role: account.Role ?? "Editor",
      }),
    );
  })
  .post("/logout-all", requireAuth, async (c) => {
    const user = c.get("user");
    await c.env.DB.prepare(
      "UPDATE Account SET TokenVersion = TokenVersion + 1 WHERE Id = ?",
    )
      .bind(user.userid)
      .run();
    c.header("Set-Cookie", sessionCookie(c.env.SESSION_COOKIE_MODE, "", 0));
    return c.json(ok(null, "All sessions revoked"));
  })
  .post("/register", requireAuth, requireAdmin, async (c) => {
    const body = await c.req.json<{ email?: string; password?: string; name?: string; role?: string }>();
    const email = body.email?.trim().toLowerCase();
    if (!email || !body.password) return c.json(fail(400, "Email and password are required"), 400);
    if (!email.includes("@")) return c.json(fail(400, "Email is invalid"), 400);
    if (body.password.length < 8) {
      return c.json(fail(400, "Password must be at least 8 characters"), 400);
    }

    const exists = await c.env.DB.prepare("SELECT Id FROM Account WHERE lower(email) = ?")
      .bind(email)
      .first();
    if (exists) return failJson(c, 409, "Email already exists");

    const { salt, hash } = await hashPassword(body.password);
    const id = crypto.randomUUID();
    const role = body.role === "Admin" ? "Admin" : "Editor";
    try {
      await c.env.DB.prepare(
        "INSERT INTO Account (Id, email, Password, Salt, Name, Role) VALUES (?, ?, ?, ?, ?, ?)",
      )
        .bind(id, email, hash, salt, body.name ?? null, role)
        .run();
    } catch (err) {
      if (err instanceof Error && /UNIQUE constraint failed/i.test(err.message)) {
        return failJson(c, 409, "Email already exists");
      }
      throw err;
    }

    return c.json(ok(null, "Register successful"));
  });
