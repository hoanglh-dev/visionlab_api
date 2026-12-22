import { SignJWT, jwtVerify } from "jose";
import type { MiddlewareHandler } from "hono";
import type { Env } from "./result";
import { fail } from "./result";

export type AuthUser = {
  userid: string;
  email: string;
  name: string;
  role: string;
};

const encoder = new TextEncoder();
const decoder = new TextDecoder();

const keyFor = (secret: string) => encoder.encode(secret);

const PBKDF2_PREFIX = "pbkdf2_sha256";
const PBKDF2_ITERATIONS = 210_000;
const SALT_BYTES = 16;

const toHex = (bytes: Uint8Array) =>
  Array.from(bytes)
    .map((b) => b.toString(16).padStart(2, "0"))
    .join("");

const fromHex = (hex: string) =>
  new Uint8Array((hex.match(/.{2}/g) ?? []).map((b) => parseInt(b, 16)));

const equalBytes = (a: Uint8Array, b: Uint8Array) => {
  if (a.length !== b.length) return false;
  let diff = 0;
  for (let i = 0; i < a.length; i++) diff |= a[i] ^ b[i];
  return diff === 0;
};

async function pbkdf2(password: string, salt: Uint8Array, iterations: number) {
  const key = await crypto.subtle.importKey("raw", encoder.encode(password), "PBKDF2", false, ["deriveBits"]);
  const bits = await crypto.subtle.deriveBits(
    { name: "PBKDF2", salt, iterations, hash: "SHA-256" },
    key,
    256,
  );
  return new Uint8Array(bits);
}

async function legacySha256(password: string, salt: Uint8Array) {
  const passwordBytes = encoder.encode(password);
  const combined = new Uint8Array(passwordBytes.length + salt.length);
  combined.set(passwordBytes, 0);
  combined.set(salt, passwordBytes.length);
  return new Uint8Array(await crypto.subtle.digest("SHA-256", combined));
}

export async function hashPassword(password: string) {
  const salt = crypto.getRandomValues(new Uint8Array(SALT_BYTES));
  const hash = await pbkdf2(password, salt, PBKDF2_ITERATIONS);
  return {
    salt,
    hash: encoder.encode(`${PBKDF2_PREFIX}$${PBKDF2_ITERATIONS}$${toHex(hash)}`),
  };
}

export function needsRehash(storedHash: Uint8Array) {
  const text = decoder.decode(storedHash);
  if (!text.startsWith(PBKDF2_PREFIX + "$")) return true;
  const iterations = Number(text.split("$")[1]);
  return !Number.isFinite(iterations) || iterations < PBKDF2_ITERATIONS;
}

export async function verifyPassword(
  password: string,
  salt: Uint8Array,
  storedHash: Uint8Array,
) {
  const text = decoder.decode(storedHash);
  if (text.startsWith(PBKDF2_PREFIX + "$")) {
    const [, iterations, hex] = text.split("$");
    const expected = fromHex(hex);
    const actual = await pbkdf2(password, salt, Number(iterations));
    return equalBytes(actual, expected);
  }
  // Accounts created before the PBKDF2 rollout still use salted SHA-256.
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
  const token = header.startsWith("Bearer ") ? header.slice(7) : "";
  if (!token) return c.json(fail(401, "Unauthorized"), 401);

  const user = await readToken(c.env.JWT_SECRET, c.env.JWT_ISSUER, token);
  if (!user) return c.json(fail(401, "Unauthorized"), 401);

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
