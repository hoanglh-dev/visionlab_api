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
