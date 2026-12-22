import { describe, expect, it } from 'vitest';
import worker from './index';
import { signToken } from './lib/auth';

const env = {
  CORS_ORIGINS: 'http://localhost:3000',
  JWT_SECRET: 'test-secret-with-at-least-32-bytes!!',
  JWT_ISSUER: 'visionlab-test',
} as any;

const call = (path: string, init?: RequestInit) =>
  worker.fetch(new Request('https://example.com' + path, init), env, {} as any);

describe('API guards', () => {
  it('serves the health check', async () => {
    const res = await call('/api/health');

    expect(res.status).toBe(200);
    expect(await res.json()).toMatchObject({ isSuccess: true, data: { status: 'ok' } });
  });

  it('requires a bearer token for protected mutations', async () => {
    const res = await call('/api/news', {
      method: 'POST',
      headers: { 'content-type': 'application/json' },
      body: '{}',
    });

    expect(res.status).toBe(401);
  });

  it('rejects malformed JSON with a 400', async () => {
    const res = await call('/api/account/login', {
      method: 'POST',
      headers: { 'content-type': 'application/json' },
      body: '{',
    });

    expect(res.status).toBe(400);
  });

  it('rejects an invalid login body', async () => {
    const res = await call('/api/account/login', {
      method: 'POST',
      headers: { 'content-type': 'application/json' },
      body: JSON.stringify({ email: 'not-an-email' }),
    });

    expect(res.status).toBe(400);
  });

  it('uses the real HTTP status for errors', async () => {
    const cases: Array<[string, RequestInit | undefined, number]> = [
      ['/api/search', undefined, 400],
      ['/api/news', { method: 'POST', headers: { 'content-type': 'application/json' }, body: '{}' }, 401],
      ['/api/does-not-exist', undefined, 404],
    ];
    for (const [path, init, status] of cases) {
      expect((await call(path, init)).status).toBe(status);
    }
  });

  it('rejects a token signed with another secret', async () => {
    const token = await signToken('another-secret-with-32-bytes-long!!!', 'visionlab-test', {
      userid: '1',
      email: 'editor@example.com',
      name: 'Test Editor',
      role: 'Admin',
      tokenVersion: 0,
    });
    const res = await call('/api/news', {
      method: 'POST',
      headers: { authorization: 'Bearer ' + token, 'content-type': 'application/json' },
      body: '{}',
    });

    expect(res.status).toBe(401);
  });
});
