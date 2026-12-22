import { Miniflare } from 'miniflare';
import { afterAll, beforeAll, beforeEach, describe, expect, it } from 'vitest';
import worker from '../src/index';
import { signToken } from '../src/lib/auth';
import { resolveBySlugOrId, uniqueSlug } from '../src/lib/db';

const secret = 'test-secret-with-at-least-32-bytes!!';
const issuer = 'visionlab-test';

let mf: Miniflare;
let db: any;

const env = (overrides: Record<string, unknown> = {}) =>
  ({
    DB: db,
    JWT_SECRET: secret,
    JWT_ISSUER: issuer,
    CORS_ORIGINS: 'http://localhost:3000',
    ...overrides,
  }) as any;

const call = (path: string, init?: RequestInit, overrides?: Record<string, unknown>) =>
  worker.fetch(new Request('https://example.com' + path, init), env(overrides), {} as any);

const login = async (email: string, password: string) => {
  const res = await call('/api/account/login', {
    method: 'POST',
    headers: { 'content-type': 'application/json' },
    body: JSON.stringify({ email, password }),
  });
  const setCookie = res.headers.get('set-cookie') ?? '';
  return {
    status: res.status,
    body: (await res.json()) as any,
    setCookie,
    token: setCookie.match(/token=([^;]+)/)?.[1] ?? '',
  };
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

const insertAccount = async (id: string, email: string, role: string, password = 'right-password') => {
  const salt = crypto.getRandomValues(new Uint8Array(16));
  const hash = await legacyHash(password, salt);
  await db
    .prepare(
      'INSERT INTO Account (Id, email, Password, Salt, Name, Role, TokenVersion) VALUES (?, ?, ?, ?, ?, ?, 0)',
    )
    .bind(id, email, hash, salt, 'Test Account', role)
    .run();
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
      'CREATE TABLE Account (Id TEXT PRIMARY KEY, email TEXT, Password BLOB, Salt BLOB, Name TEXT, Role TEXT, TokenVersion INTEGER NOT NULL DEFAULT 0)',
    )
    .run();
  await db.prepare('CREATE UNIQUE INDEX idx_account_email ON Account(lower(email))').run();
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
  it('rejects a wrong password and records the failure', async () => {
    await insertAccount('acc-1', 'editor@example.com', 'Admin');

    expect((await login('editor@example.com', 'wrong')).status).toBe(401);

    const row = await db
      .prepare('SELECT Count FROM LoginAttempt WHERE Key = ?')
      .bind('editor@example.com')
      .first();
    expect(row.Count).toBe(1);
  });

  it('accepts a legacy hash, sets an HttpOnly cookie and upgrades the hash', async () => {
    await insertAccount('acc-1', 'editor@example.com', 'Admin');

    const res = await login('editor@example.com', 'right-password');

    expect(res.status).toBe(200);
    expect(res.body.data.account.role).toBe('Admin');
    expect(res.body.data.token).toBeUndefined();
    expect(res.setCookie).toMatch(/HttpOnly/);
    expect(res.setCookie).toMatch(/SameSite=Lax/);
    expect(await storedPassword()).toMatch(/^\$2[aby]\$/);

    const me = await call('/api/account/me', { headers: { cookie: 'token=' + res.token } });
    expect(me.status).toBe(200);
    expect((await me.json() as any).data.email).toBe('editor@example.com');
  });

  it('matches the email case-insensitively', async () => {
    await insertAccount('acc-1', 'editor@example.com', 'Admin');

    expect((await login('Editor@Example.COM', 'right-password')).status).toBe(200);
  });

  it('revokes every session by bumping the token version', async () => {
    await insertAccount('acc-1', 'editor@example.com', 'Admin');
    const res = await login('editor@example.com', 'right-password');

    const revoke = await call('/api/account/logout-all', {
      method: 'POST',
      headers: { cookie: 'token=' + res.token },
    });
    expect(revoke.status).toBe(200);

    const row = await db.prepare('SELECT TokenVersion FROM Account WHERE Id = ?').bind('acc-1').first();
    expect(row.TokenVersion).toBe(1);

    const me = await call('/api/account/me', { headers: { cookie: 'token=' + res.token } });
    expect(me.status).toBe(401);
  });

  it('locks an email after ten failures', async () => {
    for (let i = 0; i < 10; i++) expect((await login('nobody@example.com', 'wrong')).status).toBe(401);

    expect((await login('nobody@example.com', 'wrong')).status).toBe(429);
  });

  it('only lets admins register accounts and defaults them to Editor', async () => {
    await insertAccount('editor-id', 'editor@example.com', 'Editor');
    await insertAccount('admin-id', 'admin@example.com', 'Admin');

    const editor = await signToken(secret, issuer, {
      userid: 'editor-id',
      email: 'editor@example.com',
      name: 'Editor',
      role: 'Editor',
      tokenVersion: 0,
    });
    const admin = await signToken(secret, issuer, {
      userid: 'admin-id',
      email: 'admin@example.com',
      name: 'Admin',
      role: 'Admin',
      tokenVersion: 0,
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

    const duplicate = await call('/api/account/register', {
      method: 'POST',
      headers: { authorization: 'Bearer ' + admin, 'content-type': 'application/json' },
      body: JSON.stringify({ email: 'EDITOR@example.com', password: 'long-enough-password' }),
    });
    expect(duplicate.status).toBe(409);

    const row = await db
      .prepare('SELECT Role FROM Account WHERE email = ?')
      .bind('new@example.com')
      .first();
    expect(row.Role).toBe('Editor');
  });
});

describe('write validation', () => {
  it('rejects an invalid news body before touching the database', async () => {
    await insertAccount('acc-1', 'editor@example.com', 'Admin');
    const token = await signToken(secret, issuer, {
      userid: 'acc-1',
      email: 'editor@example.com',
      name: 'Test Account',
      role: 'Admin',
      tokenVersion: 0,
    });

    const res = await call('/api/news', {
      method: 'POST',
      headers: { authorization: 'Bearer ' + token, 'content-type': 'application/json' },
      body: '{}',
    });

    expect(res.status).toBe(400);
  });
});

describe('db helpers', () => {
  it('generates unique slugs and resolves by id or slug', async () => {
    await db.prepare('CREATE TABLE Member (Id TEXT PRIMARY KEY, Slug TEXT)').run();
    try {
      await db.prepare('INSERT INTO Member (Id, Slug) VALUES (?, ?)').bind('123e4567-e89b-12d3-a456-426614174000', 'hello-world').run();

      expect(await uniqueSlug(db, 'Member', 'Hello World')).toBe('hello-world-2');
      expect(await resolveBySlugOrId<{ Id: string }>(db, 'Member', '123e4567-e89b-12d3-a456-426614174000')).toMatchObject({ Id: '123e4567-e89b-12d3-a456-426614174000' });
      expect(await resolveBySlugOrId<{ Id: string }>(db, 'Member', 'hello-world')).toMatchObject({
        Id: '123e4567-e89b-12d3-a456-426614174000',
      });
    } finally {
      await db.prepare('DROP TABLE Member').run();
    }
  });
});

describe('media deletion', () => {  it('only deletes keys inside an upload folder', async () => {
    await insertAccount('acc-1', 'editor@example.com', 'Admin');
    const token = await signToken(secret, issuer, {
      userid: 'acc-1',
      email: 'editor@example.com',
      name: 'Test Account',
      role: 'Admin',
      tokenVersion: 0,
    });
    const headers = { authorization: 'Bearer ' + token };

    const outside = await call('/api/imageupload/private/secret.txt', { method: 'DELETE', headers });
    expect(outside.status).toBe(400);

    const noBinding = await call(
      '/api/imageupload/news/photo.png',
      { method: 'DELETE', headers },
      { MEDIA: undefined },
    );
    expect(noBinding.status).toBe(503);

    const missing = await call(
      '/api/imageupload/news/missing.png',
      { method: 'DELETE', headers },
      { MEDIA: { head: async () => null, delete: async () => undefined } },
    );
    expect(missing.status).toBe(404);

    const deleted: string[] = [];
    const media = {
      head: async (key: string) => ({ key }),
      delete: async (key: string) => {
        deleted.push(key);
      },
    };
    const done = await call(
      '/api/imageupload/news/photo.png',
      { method: 'DELETE', headers },
      { MEDIA: media },
    );
    expect(done.status).toBe(200);
    expect(deleted).toEqual(['news/photo.png']);
  });
});
