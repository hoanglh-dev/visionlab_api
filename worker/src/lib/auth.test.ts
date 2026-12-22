import { describe, expect, it } from 'vitest';
import {
  hashPassword,
  needsRehash,
  readToken,
  signToken,
  verifyPassword,
} from './auth';

const issuer = 'visionlab-test';
const secret = 'test-secret-with-at-least-32-bytes!!';
const user = { userid: '42', email: 'editor@example.com', name: 'Test Editor', role: 'Admin' };

const legacyHash = async (password: string, salt: Uint8Array) => {
  const encoder = new TextEncoder();
  const passwordBytes = encoder.encode(password);
  const combined = new Uint8Array(passwordBytes.length + salt.length);
  combined.set(passwordBytes, 0);
  combined.set(salt, passwordBytes.length);
  return new Uint8Array(await crypto.subtle.digest('SHA-256', combined));
};

describe('JWT sessions', () => {
  it('round-trips the user claims', async () => {
    const token = await signToken(secret, issuer, user);
    expect(await readToken(secret, issuer, token)).toEqual(user);
  });

  it('rejects a token signed with another secret', async () => {
    const token = await signToken(secret, issuer, user);
    expect(await readToken(secret + 'x', issuer, token)).toBeNull();
  });

  it('rejects a token from another issuer', async () => {
    const token = await signToken(secret, issuer, user);
    expect(await readToken(secret, 'another-issuer', token)).toBeNull();
  });

  it('rejects malformed input', async () => {
    expect(await readToken(secret, issuer, 'not-a-jwt')).toBeNull();
  });
});

describe('password hashing', () => {
  it('accepts the right password and rejects a wrong one', async () => {
    const { salt, hash } = await hashPassword('correct horse battery staple');
    expect(await verifyPassword('correct horse battery staple', salt, hash)).toBe(true);
    expect(await verifyPassword('correct horse battery stapl', salt, hash)).toBe(false);
  });

  it('uses a fresh salt for every hash', async () => {
    const a = await hashPassword('same password');
    const b = await hashPassword('same password');
    expect(Array.from(a.salt)).not.toEqual(Array.from(b.salt));
    expect(Array.from(a.hash)).not.toEqual(Array.from(b.hash));
  });

  it('does not flag PBKDF2 hashes for rehashing', async () => {
    const { hash } = await hashPassword('new password');
    expect(needsRehash(hash)).toBe(false);
  });

  it('flags PBKDF2 hashes with fewer iterations for rehashing', () => {
    expect(needsRehash(new TextEncoder().encode('pbkdf2_sha256$1000$deadbeef'))).toBe(true);
  });

  it('still verifies legacy SHA-256 hashes and flags them for rehashing', async () => {
    const salt = crypto.getRandomValues(new Uint8Array(16));
    const hash = await legacyHash('old password', salt);

    expect(await verifyPassword('old password', salt, hash)).toBe(true);
    expect(await verifyPassword('wrong password', salt, hash)).toBe(false);
    expect(needsRehash(hash)).toBe(true);
  });
});
