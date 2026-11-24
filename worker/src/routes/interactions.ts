import { Hono } from "hono";
import type { AppEnv } from "../lib/types";
import { fail, ok } from "../lib/result";
import { requireAuth } from "../lib/auth";

const now = () => new Date().toISOString().slice(0, 19).replace("T", " ");

const commentDto = (r: any) => ({
  id: r.Id,
  newsId: r.NewsId,
  authorName: r.AuthorName,
  content: r.Content,
  token: r.Token,
  isDeleted: Boolean(r.IsDeleted),
  createdAt: r.CreatedAt,
});

const replyDto = (r: any) => ({
  id: r.Id,
  commentId: r.CommentId,
  authorName: r.AuthorName,
  content: r.Content,
  token: r.Token,
  isDeleted: Boolean(r.IsDeleted),
  createdAt: r.CreatedAt,
});

const reactionDto = (r: any) => ({
  id: r.Id,
  newsId: r.NewsId,
  reactionType: r.ReactionType,
  token: r.Token,
  isDeleted: Boolean(r.IsDeleted),
  createdAt: r.CreatedAt,
});

const commentReactionDto = (r: any) => ({
  id: r.Id,
  commentId: r.CommentId,
  reactionType: r.ReactionType,
  token: r.Token,
  isDeleted: Boolean(r.IsDeleted),
  createdAt: r.CreatedAt,
});

export const commentRoutes = new Hono<AppEnv>()
  .get("/news/:newsId", async (c) => {
    const rows = await c.env.DB.prepare(
      "SELECT * FROM Comments WHERE NewsId = ? AND COALESCE(IsDeleted,0)=0 ORDER BY CreatedAt ASC",
    )
      .bind(c.req.param("newsId"))
      .all<any>();
    return c.json(ok((rows.results ?? []).map(commentDto)));
  })
  .get("/:id", async (c) => {
    const row = await c.env.DB.prepare(
      "SELECT * FROM Comments WHERE Id = ? AND COALESCE(IsDeleted,0)=0",
    )
      .bind(c.req.param("id"))
      .first<any>();
    if (!row) return c.json(fail(404, "Comment not found"));
    return c.json(ok(commentDto(row)));
  })
  .post("/", requireAuth, async (c) => {
    const body = await c.req.json<any>();
    const id = crypto.randomUUID();
    await c.env.DB.prepare(
      "INSERT INTO Comments (Id, NewsId, AuthorName, Content, Token, IsDeleted, CreatedAt) VALUES (?, ?, ?, ?, ?, 0, ?)",
    )
      .bind(id, body.newsId, body.authorName ?? null, body.content, body.token ?? null, now())
      .run();
    return c.json(ok(id, "Comment created", 201));
  })
  .put("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const existing = await c.env.DB.prepare(
      "SELECT Id FROM Comments WHERE Id = ? AND COALESCE(IsDeleted,0)=0",
    )
      .bind(id)
      .first();
    if (!existing) return c.json(fail(404, "Comment not found"));
    const body = await c.req.json<any>();
    await c.env.DB.prepare(
      "UPDATE Comments SET Content = ?, AuthorName = ?, Token = ? WHERE Id = ?",
    )
      .bind(body.content, body.authorName ?? null, body.token ?? null, id)
      .run();
    return c.json(ok(null, "Comment updated"));
  })
  .delete("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const existing = await c.env.DB.prepare("SELECT Id FROM Comments WHERE Id = ?")
      .bind(id)
      .first();
    if (!existing) return c.json(fail(404, "Comment not found"));
    await c.env.DB.prepare("DELETE FROM Comments WHERE Id = ?").bind(id).run();
    return c.json(ok(null, "Comment deleted"));
  });

export const replyRoutes = new Hono<AppEnv>()
  .get("/comment/:commentId", async (c) => {
    const rows = await c.env.DB.prepare(
      "SELECT * FROM Replies WHERE CommentId = ? AND COALESCE(IsDeleted,0)=0 ORDER BY CreatedAt ASC",
    )
      .bind(c.req.param("commentId"))
      .all<any>();
    return c.json(ok((rows.results ?? []).map(replyDto)));
  })
  .get("/:id", async (c) => {
    const row = await c.env.DB.prepare(
      "SELECT * FROM Replies WHERE Id = ? AND COALESCE(IsDeleted,0)=0",
    )
      .bind(c.req.param("id"))
      .first<any>();
    if (!row) return c.json(fail(404, "Reply not found"));
    return c.json(ok(replyDto(row)));
  })
  .post("/", requireAuth, async (c) => {
    const body = await c.req.json<any>();
    const id = crypto.randomUUID();
    await c.env.DB.prepare(
      "INSERT INTO Replies (Id, CommentId, AuthorName, Content, Token, IsDeleted, CreatedAt) VALUES (?, ?, ?, ?, ?, 0, ?)",
    )
      .bind(id, body.commentId, body.authorName ?? null, body.content, body.token ?? null, now())
      .run();
    return c.json(ok(id, "Reply created", 201));
  })
  .put("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const existing = await c.env.DB.prepare("SELECT Id FROM Replies WHERE Id = ?")
      .bind(id)
      .first();
    if (!existing) return c.json(fail(404, "Reply not found"));
    const body = await c.req.json<any>();
    await c.env.DB.prepare(
      "UPDATE Replies SET Content = ?, AuthorName = ?, Token = ? WHERE Id = ?",
    )
      .bind(body.content, body.authorName ?? null, body.token ?? null, id)
      .run();
    return c.json(ok(null, "Reply updated"));
  })
  .delete("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const existing = await c.env.DB.prepare("SELECT Id FROM Replies WHERE Id = ?")
      .bind(id)
      .first();
    if (!existing) return c.json(fail(404, "Reply not found"));
    await c.env.DB.prepare("DELETE FROM Replies WHERE Id = ?").bind(id).run();
    return c.json(ok(null, "Reply deleted"));
  });

export const reactionRoutes = new Hono<AppEnv>()
  .get("/news/:newsId", async (c) => {
    const rows = await c.env.DB.prepare(
      "SELECT * FROM Reactions WHERE NewsId = ? AND COALESCE(IsDeleted,0)=0 ORDER BY CreatedAt ASC",
    )
      .bind(c.req.param("newsId"))
      .all<any>();
    return c.json(ok((rows.results ?? []).map(reactionDto)));
  })
  .get("/:id", async (c) => {
    const row = await c.env.DB.prepare(
      "SELECT * FROM Reactions WHERE Id = ? AND COALESCE(IsDeleted,0)=0",
    )
      .bind(c.req.param("id"))
      .first<any>();
    if (!row) return c.json(fail(404, "Reaction not found"));
    return c.json(ok(reactionDto(row)));
  })
  .post("/", requireAuth, async (c) => {
    const body = await c.req.json<any>();
    const id = crypto.randomUUID();
    await c.env.DB.prepare(
      "INSERT INTO Reactions (Id, NewsId, ReactionType, Token, IsDeleted, CreatedAt) VALUES (?, ?, ?, ?, 0, ?)",
    )
      .bind(id, body.newsId, body.reactionType, body.token ?? null, now())
      .run();
    return c.json(ok(id, "Reaction created", 201));
  })
  .put("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const existing = await c.env.DB.prepare("SELECT Id FROM Reactions WHERE Id = ?")
      .bind(id)
      .first();
    if (!existing) return c.json(fail(404, "Reaction not found"));
    const body = await c.req.json<any>();
    await c.env.DB.prepare(
      "UPDATE Reactions SET ReactionType = ?, Token = ? WHERE Id = ?",
    )
      .bind(body.reactionType, body.token ?? null, id)
      .run();
    return c.json(ok(null, "Reaction updated"));
  })
  .delete("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const existing = await c.env.DB.prepare("SELECT Id FROM Reactions WHERE Id = ?")
      .bind(id)
      .first();
    if (!existing) return c.json(fail(404, "Reaction not found"));
    await c.env.DB.prepare("DELETE FROM Reactions WHERE Id = ?").bind(id).run();
    return c.json(ok(null, "Reaction deleted"));
  });

export const commentReactionRoutes = new Hono<AppEnv>()
  .get("/comment/:commentId", async (c) => {
    const rows = await c.env.DB.prepare(
      "SELECT * FROM CommentReactions WHERE CommentId = ? AND COALESCE(IsDeleted,0)=0 ORDER BY CreatedAt ASC",
    )
      .bind(c.req.param("commentId"))
      .all<any>();
    return c.json(ok((rows.results ?? []).map(commentReactionDto)));
  })
  .get("/:id", async (c) => {
    const row = await c.env.DB.prepare(
      "SELECT * FROM CommentReactions WHERE Id = ? AND COALESCE(IsDeleted,0)=0",
    )
      .bind(c.req.param("id"))
      .first<any>();
    if (!row) return c.json(fail(404, "Comment reaction not found"));
    return c.json(ok(commentReactionDto(row)));
  })
  .post("/", requireAuth, async (c) => {
    const body = await c.req.json<any>();
    const id = crypto.randomUUID();
    await c.env.DB.prepare(
      "INSERT INTO CommentReactions (Id, CommentId, ReactionType, Token, IsDeleted, CreatedAt) VALUES (?, ?, ?, ?, 0, ?)",
    )
      .bind(id, body.commentId, body.reactionType, body.token ?? null, now())
      .run();
    return c.json(ok(id, "Comment reaction created", 201));
  })
  .put("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const existing = await c.env.DB.prepare("SELECT Id FROM CommentReactions WHERE Id = ?")
      .bind(id)
      .first();
    if (!existing) return c.json(fail(404, "Comment reaction not found"));
    const body = await c.req.json<any>();
    await c.env.DB.prepare(
      "UPDATE CommentReactions SET ReactionType = ?, Token = ? WHERE Id = ?",
    )
      .bind(body.reactionType, body.token ?? null, id)
      .run();
    return c.json(ok(null, "Comment reaction updated"));
  })
  .delete("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const existing = await c.env.DB.prepare("SELECT Id FROM CommentReactions WHERE Id = ?")
      .bind(id)
      .first();
    if (!existing) return c.json(fail(404, "Comment reaction not found"));
    await c.env.DB.prepare("DELETE FROM CommentReactions WHERE Id = ?").bind(id).run();
    return c.json(ok(null, "Comment reaction deleted"));
  });
