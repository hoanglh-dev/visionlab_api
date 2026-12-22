import { SignJWT, jwtVerify } from "jose";
import bcrypt from "bcryptjs";
import type { MiddlewareHandler } from "hono";
import type { Env } from "./result";
import { fail } from "./result";

export type AuthUser = {
  userid: string;
  email: string;
  name: string;
  role: string;
  tokenVersion: number;
};

const encoder = new TextEncoder();
const decoder = new TextDecoder();

const keyFor = (secret: string) => encoder.encode(secret);

const BCRYPT_ROUNDS = 10;
const BCRYPT_HASH = /^\$2[aby]\$\d{2}\$/;

const equalBytes = (a: Uint8Array, b: Uint8Array) => {
  if (a.length !== b.length) return false;
  let diff = 0;
  for (let i = 0; i < a.length; i++) diff |= a[i] ^ b[i];
  return diff === 0;
};

async function legacySha256(password: string, salt: Uint8Array) {
  const passwordBytes = encoder.encode(password);
  const combined = new Uint8Array(passwordBytes.length + salt.length);
  combined.set(passwordBytes, 0);
  combined.set(salt, passwordBytes.length);
  return new Uint8Array(await crypto.subtle.digest("SHA-256", combined));
}

export async function hashPassword(password: string) {
  // bcrypt embeds its own random salt in the returned string.
  const hash = await bcrypt.hash(password, BCRYPT_ROUNDS);
  return { salt: new Uint8Array(0), hash: encoder.encode(hash) };
}

export function needsRehash(storedHash: Uint8Array) {
  const text = decoder.decode(storedHash);
  if (!BCRYPT_HASH.test(text)) return true;
  const rounds = Number(text.split("$")[2]);
  return !Number.isFinite(rounds) || rounds < BCRYPT_ROUNDS;
}

export async function verifyPassword(
  password: string,
  salt: Uint8Array,
  storedHash: Uint8Array,
) {
  const text = decoder.decode(storedHash);
  if (BCRYPT_HASH.test(text)) {
    try {
      return await bcrypt.compare(password, text);
    } catch {
      return false;
    }
  }
  // Accounts created before the bcrypt rollout still use salted SHA-256.
  const legacy = await legacySha256(password, salt);
  return equalBytes(legacy, storedHash);
}

export async function signToken(
  secret: string,
  issuer: string,
  user: AuthUser,
): Promise<string> {
  return new SignJWT({
    userid: user.userid,
    email: user.email,
    name: user.name,
    role: user.role,
    ver: user.tokenVersion,
  })
    .setProtectedHeader({ alg: "HS256", typ: "JWT" })
    .setIssuer(issuer)
    .setAudience(issuer)
    .setIssuedAt()
    .setExpirationTime("7d")
    .sign(keyFor(secret));
}

export async function readToken(
  secret: string,
  issuer: string,
  token: string,
): Promise<AuthUser | null> {
  try {
    const { payload } = await jwtVerify(token, keyFor(secret), {
      issuer,
      algorithms: ["HS256"],
    });
    return {
      userid: String(payload.userid ?? ""),
      email: String(payload.email ?? ""),
      name: String(payload.name ?? ""),
      role: String(payload.role ?? ""),
      tokenVersion: Number(payload.ver ?? -1),
    };
  } catch {
    return null;
  }
}

export const requireAuth: MiddlewareHandler<{
  Bindings: Env;
  Variables: { user: AuthUser };
}> = async (c, next) => {
  const header = c.req.header("Authorization") ?? "";
  const cookie = c.req.header("Cookie") ?? "";
  const cookieToken = cookie.match(/(?:^|;\s*)token=([^;]+)/)?.[1] ?? "";
  const token = header.startsWith("Bearer ") ? header.slice(7) : cookieToken;
  if (!token) return c.json(fail(401, "Unauthorized"), 401);

  const user = await readToken(c.env.JWT_SECRET, c.env.JWT_ISSUER, token);
  if (!user) return c.json(fail(401, "Unauthorized"), 401);

  // A token stays valid only while its version matches the account row.
  const account = await c.env.DB.prepare("SELECT TokenVersion FROM Account WHERE Id = ?")
    .bind(user.userid)
    .first<{ TokenVersion: number }>();
  if (!account || account.TokenVersion !== user.tokenVersion) {
    return c.json(fail(401, "Unauthorized"), 401);
  }

  c.set("user", user);
  await next();
};

export const requireAdmin: MiddlewareHandler<{
  Bindings: Env;
  Variables: { user: AuthUser };
}> = async (c, next) => {
  if (c.get("user").role !== "Admin") return c.json(fail(403, "Forbidden"), 403);
  await next();
};
