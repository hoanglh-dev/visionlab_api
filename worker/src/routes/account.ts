import { Hono } from "hono";
import type { AppEnv } from "../lib/types";
import { fail, ok } from "../lib/result";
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
};

const MAX_ATTEMPTS = 10;
const WINDOW_SECONDS = 15 * 60;

const toBytes = (value: AccountRow["Password"]): Uint8Array | null => {
  if (!value) return null;
  return value instanceof Uint8Array ? value : new Uint8Array(value);
};

const nowSeconds = () => Math.floor(Date.now() / 1000);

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
    const email = body.email?.trim();
    const password = body.password ?? "";
    if (!email || !password) return c.json(fail(400, "Email and password are required"), 400);

    const attemptKey = email.toLowerCase();
    if (await isLockedOut(c.env.DB, attemptKey)) {
      return c.json(fail(429, "Too many attempts. Try again later."), 429);
    }

    const account = await c.env.DB.prepare(
      "SELECT Id, email, Password, Salt, Name, Role FROM Account WHERE email = ?",
    )
      .bind(email)
      .first<AccountRow>();

    const salt = toBytes(account?.Salt ?? null);
    const hash = toBytes(account?.Password ?? null);
    if (!account || !salt || !hash || !(await verifyPassword(password, salt, hash))) {
      await recordFailure(c.env.DB, attemptKey);
      return c.json(fail(401, "Invalid email or password"), 401);
    }

    await clearFailures(c.env.DB, attemptKey);

    // Upgrade old salted SHA-256 hashes on the next successful login.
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
    });

    return c.json(
      ok(
        {
          token,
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
  .post("/register", requireAuth, requireAdmin, async (c) => {
    const body = await c.req.json<{ email?: string; password?: string; name?: string; role?: string }>();
    const email = body.email?.trim();
    if (!email || !body.password) return c.json(fail(400, "Email and password are required"), 400);
    if (!email.includes("@")) return c.json(fail(400, "Email is invalid"), 400);
    if (body.password.length < 8) {
      return c.json(fail(400, "Password must be at least 8 characters"), 400);
    }

    const exists = await c.env.DB.prepare("SELECT Id FROM Account WHERE email = ?")
      .bind(email)
      .first();
    if (exists) return c.json(fail(409, "Email already exists"), 409);

    const { salt, hash } = await hashPassword(body.password);
    const id = crypto.randomUUID();
    const role = body.role === "Admin" ? "Admin" : "Editor";
    await c.env.DB.prepare(
      "INSERT INTO Account (Id, email, Password, Salt, Name, Role) VALUES (?, ?, ?, ?, ?, ?)",
    )
      .bind(id, email, hash, salt, body.name ?? null, role)
      .run();

    return c.json(ok(null, "Register successful"));
  });
