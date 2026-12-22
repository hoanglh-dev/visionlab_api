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

  it('rejects a token signed with another secret', async () => {
    const token = await signToken('another-secret-with-32-bytes-long!!!', 'visionlab-test', {
      userid: '1',
      email: 'editor@example.com',
      name: 'Test Editor',
      role: 'Admin',
    });
    const res = await call('/api/news', {
      method: 'POST',
      headers: { authorization: 'Bearer ' + token, 'content-type': 'application/json' },
      body: '{}',
    });

    expect(res.status).toBe(401);
  });

  it('forbids non-admin accounts from registering users', async () => {
    const token = await signToken(env.JWT_SECRET, env.JWT_ISSUER, {
      userid: '1',
      email: 'editor@example.com',
      name: 'Test Editor',
      role: 'Editor',
    });
    const res = await call('/api/account/register', {
      method: 'POST',
      headers: { authorization: 'Bearer ' + token, 'content-type': 'application/json' },
      body: JSON.stringify({ email: 'new@example.com', password: 'long-enough' }),
    });

    expect(res.status).toBe(403);
  });
});
