import { Hono } from "hono";
import { cors } from "hono/cors";
import type { AppEnv } from "./lib/types";
import { fail } from "./lib/result";
import { memberRoutes } from "./routes/member";
import { newsRoutes } from "./routes/news";
import { publicationRoutes } from "./routes/publication";
import { productRoutes, publicationTypeRoutes, newsCategoryRoutes } from "./routes/lookups";
import { searchRoutes } from "./routes/search";
import { accountRoutes } from "./routes/account";
import { imageUploadRoutes } from "./routes/imageupload";
import {
  commentRoutes,
  replyRoutes,
  reactionRoutes,
  commentReactionRoutes,
} from "./routes/interactions";

const app = new Hono<AppEnv>();

app.use("*", async (c, next) => {
  const allowed = (c.env.CORS_ORIGINS || "")
    .split(",")
    .map((origin) => origin.trim())
    .filter(Boolean);
  const middleware = cors({
    origin: (origin) => {
      if (!origin) return allowed[0] ?? "";
      return allowed.includes(origin) ? origin : "";
    },
    allowMethods: ["GET", "POST", "PUT", "DELETE", "OPTIONS"],
    allowHeaders: ["Content-Type", "Authorization"],
    exposeHeaders: ["Content-Disposition"],
    credentials: true,
    maxAge: 86400,
  });
  return middleware(c, next);
});

app.get("/api/health", (c) =>
  c.json({ isSuccess: true, code: 200, message: "ok", data: { status: "ok" } }),
);

app.route("/api/member", memberRoutes);
app.route("/api/news", newsRoutes);
app.route("/api/publication", publicationRoutes);
app.route("/api/product", productRoutes);
app.route("/api/publicationtype", publicationTypeRoutes);
app.route("/api/newscategory", newsCategoryRoutes);
app.route("/api/search", searchRoutes);
app.route("/api/account", accountRoutes);
app.route("/api/imageupload", imageUploadRoutes);
app.route("/api/comment", commentRoutes);
app.route("/api/reply", replyRoutes);
app.route("/api/reaction", reactionRoutes);
app.route("/api/commentreaction", commentReactionRoutes);

app.notFound((c) => c.json(fail(404, "Not found"), 404));
app.onError((err, c) => {
  if (err instanceof SyntaxError) return c.json(fail(400, "Invalid JSON body"), 400);
  console.error(err);
  return c.json(fail(500, "Internal server error"), 500);
});

async function submitIndexNow(env: AppEnv["Bindings"]) {
  try {
    const sitemap = await fetch(`${env.SITE_URL}/sitemap.xml`);
    if (!sitemap.ok) return;
    const xml = await sitemap.text();
    const urls = Array.from(xml.matchAll(/<loc>([^<]+)<\/loc>/g)).map((match) => match[1]);
    if (!urls.length) return;
    await fetch("https://api.indexnow.org/indexnow", {
      method: "POST",
      headers: { "Content-Type": "application/json; charset=utf-8" },
      body: JSON.stringify({
        host: "visionlab.ai.vn",
        key: env.INDEXNOW_KEY,
        keyLocation: `${env.SITE_URL}/${env.INDEXNOW_KEY}.txt`,
        urlList: urls,
      }),
    });
  } catch (error) {
    console.error("IndexNow submit failed", error);
  }
}

export default {
  fetch: app.fetch,
  scheduled: (_event: ScheduledController, env: AppEnv["Bindings"], ctx: ExecutionContext) => {
    ctx.waitUntil(submitIndexNow(env));
  },
};
