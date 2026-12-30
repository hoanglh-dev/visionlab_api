import { Miniflare } from 'miniflare';
import { afterAll, beforeAll, describe, expect, it } from 'vitest';
import worker from '../src/index';

let mf: Miniflare;
let db: any;

const env = () =>
  ({
    DB: db,
    JWT_SECRET: 'test-secret-with-at-least-32-bytes!!',
    JWT_ISSUER: 'visionlab-test',
    CORS_ORIGINS: 'http://localhost:3000',
  }) as any;

beforeAll(async () => {
  mf = new Miniflare({
    compatibilityDate: '2026-08-01',
    modules: true,
    script: 'export default { fetch() { return new Response("ok") } }',
    d1Databases: ['DB'],
  });
  db = await mf.getD1Database('DB');
  await db.batch([
    db.prepare(`CREATE TABLE Member (
      Id TEXT PRIMARY KEY, FullName TEXT NOT NULL, Email TEXT, ResearchInterests TEXT,
      ProfileImageUrl TEXT, MemberType TEXT NOT NULL, CreatedAt TEXT, UpdatedAt TEXT, Slug TEXT)`),
    db.prepare(`CREATE TABLE Faculty (
      Id TEXT PRIMARY KEY, Title TEXT, Department TEXT, University TEXT, Address TEXT,
      Phone TEXT, Fax TEXT, ScholarProfileUrl TEXT)`),
    db.prepare(`CREATE TABLE Student (
      Id TEXT PRIMARY KEY, StudentType TEXT NOT NULL, Education TEXT,
      CurrentUniversity TEXT, Department TEXT)`),
    db.prepare(`CREATE TABLE Alumni (
      Id TEXT PRIMARY KEY, GraduationType TEXT, GraduationDate TEXT,
      CurrentAffiliation TEXT, Education TEXT)`),
  ]);
});

afterAll(async () => {
  await mf.dispose();
});

describe('member list against D1', () => {
  it('returns more than 100 members without hitting the bound-parameter cap', async () => {
    const count = 103;
    const inserts = [];
    for (let i = 0; i < count; i++) {
      const id = `m-${String(i).padStart(3, '0')}`;
      const type = i % 2 === 0 ? 'Student' : 'Faculty';
      inserts.push(
        db
          .prepare(
            'INSERT INTO Member (Id, FullName, MemberType, Slug) VALUES (?, ?, ?, ?)',
          )
          .bind(id, `Member ${i}`, type, `member-${i}`),
      );
      if (type === 'Student') {
        inserts.push(
          db
            .prepare("INSERT INTO Student (Id, StudentType) VALUES (?, 'Ph.D. Courses')")
            .bind(id),
        );
      } else {
        inserts.push(db.prepare('INSERT INTO Faculty (Id) VALUES (?)').bind(id));
      }
    }
    await db.batch(inserts);

    const res = await worker.fetch(
      new Request('https://example.com/api/member'),
      env(),
      {} as any,
    );
    expect(res.status).toBe(200);
    const body = (await res.json()) as any;
    expect(body.isSuccess).toBe(true);
    expect(body.data).toHaveLength(count);
  }, 20_000);
});
