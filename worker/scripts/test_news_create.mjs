// Self-check for news create/update defaulting PublishedDate (D1 rejects `undefined` binds).
// Run against a local `wrangler dev` (see README): node scripts/test_news_create.mjs
import { SignJWT } from "jose";
import assert from "node:assert/strict";

const BASE = process.env.API_BASE ?? "http://127.0.0.1:8787/api";
if (!['127.0.0.1', 'localhost'].includes(new URL(BASE).hostname)) throw new Error('Local API required');
if (!process.env.JWT_SECRET) throw new Error('Set a local JWT_SECRET');
const secret = new TextEncoder().encode(process.env.JWT_SECRET);
const token = await new SignJWT({ userid: "00000000-0000-4000-8000-000000000001", email: "editor@example.org", name: "Test" })
  .setProtectedHeader({ alg: "HS256", typ: "JWT" })
  .setIssuer("MyAwesomeApp")
  .setAudience("MyAwesomeApp")
  .setExpirationTime("1h")
  .sign(secret);

const call = async (method, path, body) => {
  const res = await fetch(`${BASE}${path}`, {
    method,
    headers: { "Content-Type": "application/json", Authorization: `Bearer ${token}` },
    body: body ? JSON.stringify(body) : undefined,
  });
  return { status: res.status, json: await res.json() };
};

// Payload exactly as the admin client sends it: no publishedDate.
const created = await call("POST", "/news", {
  title: `self-check ${Date.now()}`,
  content: "body",
  category: "News",
});
assert.equal(created.status, 200, JSON.stringify(created.json));
assert.ok(created.json.isSuccess, JSON.stringify(created.json));
const id = created.json.data;

const updated = await call("PUT", `/news/${id}`, {
  title: "self-check renamed",
  content: "body2",
  category: "News",
});
assert.ok(updated.json.isSuccess, JSON.stringify(updated.json));

const detail = await call("GET", `/news/detail/${id}`);
assert.ok(detail.json.data.publishedDate, "publishedDate should be set");
assert.ok(detail.json.data.publishedDate.startsWith("20"), detail.json.data.publishedDate);
assert.equal(detail.json.data.title, "self-check renamed");

const removed = await call("DELETE", `/news/${id}`);
assert.ok(removed.json.isSuccess, JSON.stringify(removed.json));

console.log("OK: create/update without publishedDate");
