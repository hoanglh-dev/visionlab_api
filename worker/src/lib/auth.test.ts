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
const user = {
  userid: '42',
  email: 'editor@example.com',
  name: 'Test Editor',
  role: 'Admin',
  tokenVersion: 0,
};

const encoder = new TextEncoder();

const legacyHash = async (password: string, salt: Uint8Array) => {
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

  it('produces a different bcrypt hash each time', async () => {
    const a = await hashPassword('same password');
    const b = await hashPassword('same password');
    expect(new TextDecoder().decode(a.hash)).not.toBe(new TextDecoder().decode(b.hash));
  });

  it('does not flag current bcrypt hashes for rehashing', async () => {
    const { hash } = await hashPassword('new password');
    expect(needsRehash(hash)).toBe(false);
  });

  it('flags older hash formats and weaker bcrypt costs for rehashing', () => {
    expect(needsRehash(encoder.encode('pbkdf2_sha256$210000$deadbeef'))).toBe(true);
    expect(needsRehash(encoder.encode('$2a$08$abcdefghijklmnopqrstuv'))).toBe(true);
  });

  it('still verifies legacy SHA-256 hashes and flags them for rehashing', async () => {
    const salt = crypto.getRandomValues(new Uint8Array(16));
    const hash = await legacyHash('old password', salt);

    expect(await verifyPassword('old password', salt, hash)).toBe(true);
    expect(await verifyPassword('wrong password', salt, hash)).toBe(false);
    expect(needsRehash(hash)).toBe(true);
  });
});
