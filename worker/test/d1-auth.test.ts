import { Miniflare } from 'miniflare';
import { afterAll, beforeAll, beforeEach, describe, expect, it } from 'vitest';
import worker from '../src/index';
import { signToken } from '../src/lib/auth';

const secret = 'test-secret-with-at-least-32-bytes!!';
const issuer = 'visionlab-test';

let mf: Miniflare;
let db: any;

const env = () =>
  ({
    DB: db,
    JWT_SECRET: secret,
    JWT_ISSUER: issuer,
    CORS_ORIGINS: 'http://localhost:3000',
  }) as any;

const call = (path: string, init?: RequestInit) =>
  worker.fetch(new Request('https://example.com' + path, init), env(), {} as any);

const login = async (email: string, password: string) => {
  const res = await call('/api/account/login', {
    method: 'POST',
    headers: { 'content-type': 'application/json' },
    body: JSON.stringify({ email, password }),
  });
  return { status: res.status, body: (await res.json()) as any };
};

const legacyHash = async (password: string, salt: Uint8Array) => {
  const encoder = new TextEncoder();
  const passwordBytes = encoder.encode(password);
  const combined = new Uint8Array(passwordBytes.length + salt.length);
  combined.set(passwordBytes, 0);
  combined.set(salt, passwordBytes.length);
  return new Uint8Array(await crypto.subtle.digest('SHA-256', combined));
};

const storedPassword = async () => {
  const row = await db.prepare('SELECT Password FROM Account LIMIT 1').first();
  return new TextDecoder().decode(
    row.Password instanceof Uint8Array ? row.Password : new Uint8Array(row.Password),
  );
};

beforeAll(async () => {
  mf = new Miniflare({
    compatibilityDate: '2026-08-01',
    modules: true,
    script: 'export default { fetch() { return new Response("ok") } }',
    d1Databases: ['DB'],
  });
  db = await mf.getD1Database('DB');
  await db
    .prepare(
      'CREATE TABLE Account (Id TEXT PRIMARY KEY, email TEXT, Password BLOB, Salt BLOB, Name TEXT, Role TEXT)',
    )
    .run();
  await db
    .prepare(
      'CREATE TABLE LoginAttempt (Key TEXT PRIMARY KEY, Count INTEGER NOT NULL DEFAULT 0, WindowStart INTEGER NOT NULL)',
    )
    .run();
});

beforeEach(async () => {
  await db.prepare('DELETE FROM Account').run();
  await db.prepare('DELETE FROM LoginAttempt').run();
});

afterAll(async () => {
  await mf.dispose();
});

describe('account login against D1', () => {
  const seed = async (password = 'right-password') => {
    const salt = crypto.getRandomValues(new Uint8Array(16));
    const hash = await legacyHash(password, salt);
    await db
      .prepare(
        'INSERT INTO Account (Id, email, Password, Salt, Name, Role) VALUES (?, ?, ?, ?, ?, ?)',
      )
      .bind('acc-1', 'editor@example.com', hash, salt, 'Editor One', 'Admin')
      .run();
  };

  it('rejects a wrong password and records the failure', async () => {
    await seed();

    expect((await login('editor@example.com', 'wrong')).status).toBe(401);

    const row = await db
      .prepare('SELECT Count FROM LoginAttempt WHERE Key = ?')
      .bind('editor@example.com')
      .first();
    expect(row.Count).toBe(1);
  });

  it('accepts a legacy hash, returns the role and upgrades it to PBKDF2', async () => {
    await seed();

    const res = await login('editor@example.com', 'right-password');

    expect(res.status).toBe(200);
    expect(res.body.data.account.role).toBe('Admin');
    expect(res.body.data.token).toBeTruthy();
    expect(await storedPassword()).toMatch(/^pbkdf2_sha256\$/);
  });

  it('locks an email after ten failures', async () => {
    for (let i = 0; i < 10; i++) expect((await login('nobody@example.com', 'wrong')).status).toBe(401);

    expect((await login('nobody@example.com', 'wrong')).status).toBe(429);
  });

  it('only lets admins register accounts and defaults them to Editor', async () => {
    const editor = await signToken(secret, issuer, {
      userid: '1',
      email: 'editor@example.com',
      name: 'Editor',
      role: 'Editor',
    });
    const admin = await signToken(secret, issuer, {
      userid: '2',
      email: 'admin@example.com',
      name: 'Admin',
      role: 'Admin',
    });
    const body = JSON.stringify({ email: 'new@example.com', password: 'long-enough-password' });

    const forbidden = await call('/api/account/register', {
      method: 'POST',
      headers: { authorization: 'Bearer ' + editor, 'content-type': 'application/json' },
      body,
    });
    expect(forbidden.status).toBe(403);

    const created = await call('/api/account/register', {
      method: 'POST',
      headers: { authorization: 'Bearer ' + admin, 'content-type': 'application/json' },
      body,
    });
    expect(created.status).toBe(200);

    const row = await db
      .prepare('SELECT Role FROM Account WHERE email = ?')
      .bind('new@example.com')
      .first();
    expect(row.Role).toBe('Editor');
  });
});
