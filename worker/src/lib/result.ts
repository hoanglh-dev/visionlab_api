import type { ContentfulStatusCode } from "hono/utils/http-status";

export type Env = {
  DB: D1Database;
  MEDIA?: R2Bucket;
  JWT_SECRET: string;
  JWT_ISSUER: string;
  CORS_ORIGINS: string;
  PUBLIC_MEDIA_BASE: string;
  R2_ENDPOINT: string;
  R2_BUCKET: string;
  R2_ACCESS_KEY_ID: string;
  R2_SECRET_ACCESS_KEY: string;
  SITE_URL: string;
  INDEXNOW_KEY: string;
  MEDIA_PREFIX?: string;
  SESSION_COOKIE_MODE?: string;
};

export type ResultModel<T = unknown> = {
  isSuccess: boolean;
  code: number;
  data: T | null;
  responseFailed: unknown;
  message: string;
};

export const ok = <T>(data: T, message = "", code = 200): ResultModel<T> => ({
  isSuccess: true,
  code,
  data,
  responseFailed: null,
  message,
});

export const fail = (code: number, message: string): ResultModel<null> => ({
  isSuccess: false,
  code,
  data: null,
  responseFailed: null,
  message,
});

type JsonContext = {
  json: (body: unknown, status?: ContentfulStatusCode) => Response;
};

// Same envelope as fail(), but the HTTP status matches the body code.
export const failJson = (c: JsonContext, code: number, message: string) =>
  c.json(fail(code, message), code as ContentfulStatusCode);
