import { SignJWT, jwtVerify } from "jose";
import type { MiddlewareHandler } from "hono";
import type { Env } from "./result";
import { fail } from "./result";

export type AuthUser = {
  userid: string;
  email: string;
  name: string;
};

const encoder = new TextEncoder();

const keyFor = (secret: string) => encoder.encode(secret);

export async function hashPassword(password: string) {
  const salt = crypto.getRandomValues(new Uint8Array(16));
  const passwordBytes = encoder.encode(password);
  const combined = new Uint8Array(passwordBytes.length + salt.length);
  combined.set(passwordBytes, 0);
  combined.set(salt, passwordBytes.length);
  const digest = await crypto.subtle.digest("SHA-256", combined);
  return { salt, hash: new Uint8Array(digest) };
}

export async function verifyPassword(
  password: string,
  salt: Uint8Array,
  storedHash: Uint8Array,
) {
  const passwordBytes = encoder.encode(password);
  const combined = new Uint8Array(passwordBytes.length + salt.length);
  combined.set(passwordBytes, 0);
  combined.set(salt, passwordBytes.length);
  const digest = new Uint8Array(await crypto.subtle.digest("SHA-256", combined));
  if (digest.length !== storedHash.length) return false;
  let diff = 0;
  for (let i = 0; i < digest.length; i++) diff |= digest[i] ^ storedHash[i];
  return diff === 0;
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
  })
    .setProtectedHeader({ alg: "HS256", typ: "JWT" })
    .setIssuer(issuer)
    .setAudience(issuer)
    .setIssuedAt()
    .setExpirationTime("1y")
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
