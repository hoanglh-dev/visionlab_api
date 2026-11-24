import { Hono } from "hono";
import type { AppEnv } from "../lib/types";
import { fail, ok } from "../lib/result";
import { hashPassword, requireAuth, signToken, verifyPassword } from "../lib/auth";

type AccountRow = {
  Id: string;
  email: string | null;
  Password: ArrayBuffer | Uint8Array | null;
  Salt: ArrayBuffer | Uint8Array | null;
  Name: string | null;
};

const toBytes = (value: AccountRow["Password"]): Uint8Array | null => {
  if (!value) return null;
  return value instanceof Uint8Array ? value : new Uint8Array(value);
};

export const accountRoutes = new Hono<AppEnv>()
  .post("/login", async (c) => {
    const body = await c.req.json<{ email?: string; password?: string }>();
    const email = body.email?.trim();
    const password = body.password ?? "";
    if (!email || !password) return c.json(fail(400, "Email and password are required"));

    const account = await c.env.DB.prepare("SELECT * FROM Account WHERE email = ?")
      .bind(email)
      .first<AccountRow>();
    if (!account) return c.json(fail(400, "Email not found"));

    const salt = toBytes(account.Salt);
    const hash = toBytes(account.Password);
    if (!salt || !hash || !(await verifyPassword(password, salt, hash))) {
      return c.json(fail(400, "Password is incorrect"));
    }

    const token = await signToken(c.env.JWT_SECRET, c.env.JWT_ISSUER, {
      userid: account.Id,
      email: account.email ?? "",
      name: account.Name ?? "",
    });

    return c.json(
      ok(
        {
          token,
          account: {
            id: account.Id,
            email: account.email,
            name: account.Name,
          },
        },
        "Login successful",
      ),
    );
  })
  .post("/register", requireAuth, async (c) => {
    const body = await c.req.json<{ email?: string; password?: string; name?: string }>();
    const email = body.email?.trim();
    if (!email || !body.password) return c.json(fail(400, "Email and password are required"));

    const exists = await c.env.DB.prepare("SELECT Id FROM Account WHERE email = ?")
      .bind(email)
      .first();
    if (exists) return c.json(fail(400, "Email already exists"));

    const { salt, hash } = await hashPassword(body.password);
    const id = crypto.randomUUID();
    await c.env.DB.prepare(
      "INSERT INTO Account (Id, email, Password, Salt, Name) VALUES (?, ?, ?, ?, ?)",
    )
      .bind(id, email, hash, salt, body.name ?? null)
      .run();

    return c.json(ok(null, "Register successful"));
  });
