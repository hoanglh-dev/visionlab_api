import { Hono } from "hono";
import { z } from "zod";
import type { AppEnv } from "../lib/types";
import { failJson, ok } from "../lib/result";
import { requireAuth } from "../lib/auth";
import { readJson } from "../lib/validate";

const attachBody = z.object({ url: z.string().url() });

const FOLDERS = ["news", "members", "publications", "products"];
const EXTENSIONS = [".jpg", ".jpeg", ".png", ".gif", ".webp"];

const enc = new TextEncoder();

const toHex = (buffer: ArrayBuffer | Uint8Array) =>
  Array.from(buffer instanceof Uint8Array ? buffer : new Uint8Array(buffer))
    .map((b) => b.toString(16).padStart(2, "0"))
    .join("");

async function sha256Hex(value: string) {
  return toHex(await crypto.subtle.digest("SHA-256", enc.encode(value)));
}

async function hmac(key: ArrayBuffer | Uint8Array, value: string) {
  const cryptoKey = await crypto.subtle.importKey(
    "raw",
    key instanceof Uint8Array ? key : new Uint8Array(key),
    { name: "HMAC", hash: "SHA-256" },
    false,
    ["sign"],
  );
  return crypto.subtle.sign("HMAC", cryptoKey, enc.encode(value));
}

function amzDate(date = new Date()) {
  const iso = date.toISOString().replace(/[:-]|\.\d{3}/g, "");
  return iso; // YYYYMMDDTHHMMSSZ
}

function encodePath(key: string) {
  return key
    .split("/")
    .map((segment) => encodeURIComponent(segment))
    .join("/");
}

async function presignPut(
  env: any,
  key: string,
  contentType: string,
): Promise<string> {
  const endpoint = env.R2_ENDPOINT as string;
  const bucket = env.R2_BUCKET as string;
  const accessKey = env.R2_ACCESS_KEY_ID as string;
  const secretKey = env.R2_SECRET_ACCESS_KEY as string;
  const region = "auto";
  const service = "s3";
  const host = new URL(endpoint).host;
  const now = amzDate();
  const shortDate = now.slice(0, 8);
  const scope = `${shortDate}/${region}/${service}/aws4_request`;
  const credential = `${accessKey}/${scope}`;
  const path = `/${bucket}/${encodePath(key)}`;

  const query = [
    ["X-Amz-Algorithm", "AWS4-HMAC-SHA256"],
    ["X-Amz-Credential", credential],
    ["X-Amz-Date", now],
    ["X-Amz-Expires", "900"],
    ["X-Amz-SignedHeaders", "content-type;host"],
  ]
    .map(([k, v]) => `${encodeURIComponent(k)}=${encodeURIComponent(v)}`)
    .join("&");

  const canonicalRequest = [
    "PUT",
    path,
    query,
    `content-type:${contentType}\nhost:${host}\n`,
    "content-type;host",
    "UNSIGNED-PAYLOAD",
  ].join("\n");

  const stringToSign = [
    "AWS4-HMAC-SHA256",
    now,
    scope,
    await sha256Hex(canonicalRequest),
  ].join("\n");

  const kDate = await hmac(enc.encode(`AWS4${secretKey}`), shortDate);
  const kRegion = await hmac(kDate, region);
  const kService = await hmac(kRegion, service);
  const kSigning = await hmac(kService, "aws4_request");
  const signature = toHex(await hmac(kSigning, stringToSign));

  return `${endpoint}${path}?${query}&X-Amz-Signature=${signature}`;
}

const publicUrl = (env: any, key: string) =>
  `${env.PUBLIC_MEDIA_BASE.replace(/\/$/, "")}/${encodePath(key)}`;

function keyFromPublicUrl(env: any, url: string): string | null {
  try {
    const parsed = new URL(url);
    const base = new URL(env.PUBLIC_MEDIA_BASE);
    if (parsed.host !== base.host || parsed.protocol !== base.protocol) return null;
    return decodeURIComponent(parsed.pathname.replace(/^\//, ""));
  } catch {
    return null;
  }
}

export const imageUploadRoutes = new Hono<AppEnv>()
  .get("/presign", requireAuth, async (c) => {
    const folder = (c.req.query("folder") ?? "").toLowerCase();
    const fileName = c.req.query("fileName") ?? "";
    const contentType = c.req.query("contentType") ?? "";
    if (!FOLDERS.includes(folder)) {
      return failJson(c, 400, `Folder is not allowed. Allowed: ${FOLDERS.join(", ")}`);
    }
    const dot = fileName.lastIndexOf(".");
    const extension = dot >= 0 ? fileName.slice(dot).toLowerCase() : "";
    if (!EXTENSIONS.includes(extension)) {
      return failJson(c, 400, `File extension '${extension}' is not allowed.`);
    }
    if (!contentType.startsWith("image/")) {
      return failJson(c, 400, "Only image content types are allowed");
    }
    const safeName = fileName.replace(/[\\/]/g, "_");
    const prefix = c.env.MEDIA_PREFIX ?? "";
    const key = `${prefix}${folder}/${crypto.randomUUID().replace(/-/g, "")}_${safeName}`;
    const uploadUrl = await presignPut(c.env, key, contentType);
    return c.json(ok({ uploadUrl, objectUrl: publicUrl(c.env, key) }, "Presigned URL generated"));
  })
  .post("/attach/news/:newsId", requireAuth, async (c) => {
    const body = await readJson(c, attachBody);
    const url = body.url ?? "";
    const key = keyFromPublicUrl(c.env, url);
    const prefix = c.env.MEDIA_PREFIX ?? "";
    if (!key || !key.startsWith(`${prefix}news/`)) return failJson(c, 400, "Invalid image URL");
    if (!c.env.MEDIA) return failJson(c, 503, "Media storage is unavailable");
    if (!(await c.env.MEDIA.head(key))) return failJson(c, 404, "Image not found");
    const newsId = c.req.param("newsId");
    const exists = await c.env.DB.prepare("SELECT Id FROM News WHERE Id = ?").bind(newsId).first();
    if (!exists) return failJson(c, 404, "News not found");
    await c.env.DB.prepare("UPDATE News SET ImageUrl = ?, UpdatedAt = CURRENT_TIMESTAMP WHERE Id = ?")
      .bind(url, newsId)
      .run();
    return c.json(ok(url, "Image attached successfully"));
  })
  .post("/attach/members/:memberId", requireAuth, async (c) => {
    const body = await readJson(c, attachBody);
    const url = body.url ?? "";
    const key = keyFromPublicUrl(c.env, url);
    const prefix = c.env.MEDIA_PREFIX ?? "";
    if (!key || !key.startsWith(`${prefix}members/`)) return failJson(c, 400, "Invalid image URL");
    if (!c.env.MEDIA) return failJson(c, 503, "Media storage is unavailable");
    if (!(await c.env.MEDIA.head(key))) return failJson(c, 404, "Image not found");
    const memberId = c.req.param("memberId");
    const exists = await c.env.DB.prepare("SELECT Id FROM Member WHERE Id = ?").bind(memberId).first();
    if (!exists) return failJson(c, 404, "Member not found");
    await c.env.DB.prepare("UPDATE Member SET ProfileImageUrl = ?, UpdatedAt = CURRENT_TIMESTAMP WHERE Id = ?")
      .bind(url, memberId)
      .run();
    return c.json(ok(url, "Image attached successfully"));
  })
  .delete("/*", requireAuth, async (c) => {
    const raw = c.req.path.replace(/^\/api\/imageupload\//, "");
    const key = decodeURIComponent(raw);
    if (!key || key.includes("..")) return failJson(c, 400, "Invalid image path");
    const prefix = c.env.MEDIA_PREFIX ?? "";
    if (!FOLDERS.some((folder) => key.startsWith(`${prefix}${folder}/`))) {
      return failJson(c, 400, "Image path is not allowed");
    }
    if (!c.env.MEDIA) return failJson(c, 503, "Media storage is unavailable");
    const object = await c.env.MEDIA.head(key);
    if (!object) return failJson(c, 404, "Image not found");
    await c.env.MEDIA.delete(key);
    return c.json(ok(null, "Image deleted successfully"));
  });
