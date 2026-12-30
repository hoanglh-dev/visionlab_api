import { Hono } from "hono";
import { z } from "zod";
import type { AppEnv } from "../lib/types";
import { failJson, ok } from "../lib/result";
import { chunk, resolveBySlugOrId, timestamp, uniqueSlug } from "../lib/db";
import { readJson } from "../lib/validate";
import { requireAuth } from "../lib/auth";

const newsBody = z.object({
  title: z.string().trim().min(1),
  content: z.string(),
  shortDescription: z.string().nullish(),
  category: z.string().nullish(),
  publishedDate: z.string().nullish(),
  authorName: z.string().nullish(),
  authorId: z.string().nullish(),
  eventDate: z.string().nullish(),
  eventLocation: z.string().nullish(),
  imageUrl: z.string().nullish(),
});

type NewsRow = {
  Id: string;
  Title: string;
  Content: string;
  ShortDescription: string | null;
  AuthorId: string | null;
  AuthorName: string | null;
  PublishedDate: string;
  Category: string | null;
  EventDate: string | null;
  EventLocation: string | null;
  ImageUrl: string | null;
  CommentsCount: number | null;
  CreatedAt: string | null;
  UpdatedAt: string | null;
  Slug: string | null;
};

const mapNews = (n: NewsRow) => ({
  id: n.Id,
  slug: n.Slug,
  title: n.Title,
  content: n.Content,
  shortDescription: n.ShortDescription,
  authorId: n.AuthorId,
  authorName: n.AuthorName,
  publishedDate: n.PublishedDate,
  category: n.Category,
  eventDate: n.EventDate,
  eventLocation: n.EventLocation,
  imageUrl: n.ImageUrl,
  commentsCount: n.CommentsCount ?? 0,
  createdAt: n.CreatedAt,
  updatedAt: n.UpdatedAt,
});

async function resolveNews(db: D1Database, idOrSlug: string) {
  return resolveBySlugOrId<NewsRow>(db, "News", idOrSlug);
}

async function newsDetail(c: any, news: NewsRow) {
  const db = c.env.DB as D1Database;
  const [author, comments, reactions, categories, publications] = await Promise.all([
    news.AuthorId
      ? db
          .prepare(
            "SELECT Id, FullName, Email, ResearchInterests, ProfileImageUrl FROM Member WHERE Id = ?",
          )
          .bind(news.AuthorId)
          .first<any>()
      : Promise.resolve(null),
    db
      .prepare(
        "SELECT * FROM Comments WHERE NewsId = ? AND COALESCE(IsDeleted,0) = 0 ORDER BY CreatedAt ASC",
      )
      .bind(news.Id)
      .all<any>(),
    db
      .prepare(
        "SELECT * FROM Reactions WHERE NewsId = ? AND COALESCE(IsDeleted,0) = 0 ORDER BY CreatedAt ASC",
      )
      .bind(news.Id)
      .all<any>(),
    db
      .prepare(
        `SELECT c.* FROM NewsCategoryRelation ncr
         JOIN NewsCategory c ON c.Id = ncr.CategoryId WHERE ncr.NewsId = ?`,
      )
      .bind(news.Id)
      .all<any>(),
    db
      .prepare(
        `SELECT p.*, pt.TypeName AS PublicationTypeName
         FROM Publication p LEFT JOIN PublicationType pt ON pt.Id = p.PublicationTypeId
         WHERE p.NewsId = ? ORDER BY p.PublishedDate DESC`,
      )
      .bind(news.Id)
      .all<any>(),
  ]);

  const commentRows = comments.results ?? [];
  const commentIds = commentRows.map((row) => row.Id as string);
  const replies: any[] = [];
  const commentReactions: any[] = [];
  for (const part of chunk(commentIds)) {
    const placeholders = part.map(() => "?").join(",");
    const [replyRes, reactionRes] = await Promise.all([
      db
        .prepare(
          `SELECT * FROM Replies WHERE CommentId IN (${placeholders}) AND COALESCE(IsDeleted,0) = 0 ORDER BY CreatedAt ASC`,
        )
        .bind(...part)
        .all<any>(),
      db
        .prepare(
          `SELECT * FROM CommentReactions WHERE CommentId IN (${placeholders}) AND COALESCE(IsDeleted,0) = 0 ORDER BY CreatedAt ASC`,
        )
        .bind(...part)
        .all<any>(),
    ]);
    replies.push(...(replyRes.results ?? []));
    commentReactions.push(...(reactionRes.results ?? []));
  }

  return {
    ...mapNews(news),
    author: author
      ? {
          id: author.Id,
          fullName: author.FullName,
          email: author.Email,
          researchInterests: author.ResearchInterests,
          profilePictureUrl: author.ProfileImageUrl,
        }
      : null,
    comments: commentRows.map((row) => ({
      id: row.Id,
      newsId: row.NewsId,
      authorName: row.AuthorName,
      token: row.Token,
      content: row.Content,
      createdAt: row.CreatedAt,
    })),
    replies: replies.map((row) => ({
      id: row.Id,
      commentId: row.CommentId,
      authorName: row.AuthorName,
      content: row.Content,
      token: row.Token,
      isDeleted: Boolean(row.IsDeleted),
      createdAt: row.CreatedAt,
    })),
    reactions: (reactions.results ?? []).map((row) => ({
      id: row.Id,
      newsId: row.NewsId,
      reactionType: row.ReactionType,
      token: row.Token,
      isDeleted: Boolean(row.IsDeleted),
      createdAt: row.CreatedAt,
    })),
    commentReactions: commentReactions.map((row) => ({
      id: row.Id,
      commentId: row.CommentId,
      reactionType: row.ReactionType,
      token: row.Token,
      isDeleted: Boolean(row.IsDeleted),
      createdAt: row.CreatedAt,
    })),
    categories: (categories.results ?? []).map((row) => ({
      id: row.Id,
      name: row.Name,
      slug: row.Slug,
      description: row.Description,
    })),
    publications: (publications.results ?? []).map((row) => ({
      id: row.Id,
      title: row.Title,
      authors: row.Authors,
      abstract: row.Abstract,
      conference: row.Conference,
      conferenceFullName: row.ConferenceFullName,
      conferenceYear: row.ConferenceYear,
      publishedDate: row.PublishedDate,
      paperUrl: row.PaperUrl,
      codeUrl: row.CodeUrl,
    })),
  };
}

export const newsRoutes = new Hono<AppEnv>()
  .get("/", async (c) => {
    const category = c.req.query("category") ?? "";
    const keyword = c.req.query("keyword")?.trim() ?? "";
    const conditions: string[] = [];
    const params: unknown[] = [];
    if (category) {
      conditions.push("Category = ?");
      params.push(category);
    }
    if (keyword) {
      conditions.push("(Title LIKE ? OR Content LIKE ? OR ShortDescription LIKE ?)");
      params.push(`%${keyword}%`, `%${keyword}%`, `%${keyword}%`);
    }
    const where = conditions.length ? `WHERE ${conditions.join(" AND ")}` : "";
    const rows = await c.env.DB.prepare(
      `SELECT * FROM News ${where} ORDER BY CreatedAt DESC`,
    )
      .bind(...params)
      .all<NewsRow>();
    return c.json(ok((rows.results ?? []).map(mapNews), "News retrieved successfully"));
  })
  .get("/latest/:count", async (c) => {
    const count = Math.max(0, Number(c.req.param("count")) || 0);
    const rows = await c.env.DB.prepare(
      "SELECT * FROM News ORDER BY PublishedDate DESC LIMIT ?",
    )
      .bind(count)
      .all<NewsRow>();
    return c.json(
      ok((rows.results ?? []).map(mapNews), "Latest news retrieved successfully"),
    );
  })
  .get("/category/:category", async (c) => {
    const category = c.req.param("category");
    if (!category) return failJson(c, 400, "Category cannot be empty");
    const exists = await c.env.DB.prepare(
      "SELECT Id FROM NewsCategory WHERE Name = ?",
    )
      .bind(category)
      .first();
    if (!exists) return failJson(c, 404, "Category not found");
    const rows = await c.env.DB.prepare(
      "SELECT * FROM News WHERE Category = ? ORDER BY CreatedAt DESC",
    )
      .bind(category)
      .all<NewsRow>();
    return c.json(
      ok((rows.results ?? []).map(mapNews), "News by category retrieved successfully"),
    );
  })
  .get("/author/:authorId", async (c) => {
    const authorId = c.req.param("authorId");
    const author = await c.env.DB.prepare("SELECT Id FROM Member WHERE Id = ?")
      .bind(authorId)
      .first();
    if (!author) return failJson(c, 404, "Author not found");
    const rows = await c.env.DB.prepare(
      "SELECT * FROM News WHERE AuthorId = ? ORDER BY CreatedAt DESC",
    )
      .bind(authorId)
      .all<NewsRow>();
    return c.json(
      ok((rows.results ?? []).map(mapNews), "News by author retrieved successfully"),
    );
  })
  .get("/detail/:id", async (c) => {
    const news = await resolveNews(c.env.DB, c.req.param("id"));
    if (!news) return failJson(c, 404, "News not found");
    return c.json(ok(await newsDetail(c, news), "News details retrieved successfully"));
  })
  .get("/:id", async (c) => {
    const news = await resolveNews(c.env.DB, c.req.param("id"));
    if (!news) return failJson(c, 404, "News not found");
    return c.json(ok(await newsDetail(c, news), "News retrieved successfully"));
  })
  .post("/", requireAuth, async (c) => {
    const body = await readJson(c, newsBody);
    const db = c.env.DB;
    if (body.category) {
      const cat = await db.prepare("SELECT Id FROM NewsCategory WHERE Name = ?").bind(body.category).first();
      if (!cat) return failJson(c, 400, "The specified category does not exist");
    }
    const id = crypto.randomUUID();
    const slug = await uniqueSlug(db, "News", body.title);
    const now = timestamp();
    await db.prepare(
      `INSERT INTO News (Id, Title, Slug, Content, ShortDescription, Category, PublishedDate, AuthorName, AuthorId, EventDate, EventLocation, ImageUrl, CreatedAt, CommentsCount)
       VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, 0)`,
    )
      .bind(
        id,
        body.title,
        slug,
        body.content,
        body.shortDescription ?? null,
        body.category ?? null,
        body.publishedDate || now,
        body.authorName ?? null,
        body.authorId ?? null,
        body.eventDate ?? null,
        body.eventLocation ?? null,
        body.imageUrl ?? null,
        now,
      )
      .run();
    return c.json(ok(id, "News created successfully", 201));
  })
  .put("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const body = await readJson(c, newsBody);
    const db = c.env.DB;
    const existing = await db
      .prepare("SELECT Id, PublishedDate FROM News WHERE Id = ?")
      .bind(id)
      .first<{ Id: string; PublishedDate: string | null }>();
    if (!existing) return failJson(c, 404, "News not found");
    if (body.category) {
      const cat = await db.prepare("SELECT Id FROM NewsCategory WHERE Name = ?").bind(body.category).first();
      if (!cat) return failJson(c, 400, "The specified category does not exist");
    }
    const now = timestamp();
    await db.prepare(
      `UPDATE News SET Title = ?, Content = ?, ShortDescription = ?, Category = ?, PublishedDate = ?, AuthorName = ?, AuthorId = ?, EventDate = ?, EventLocation = ?, ImageUrl = ?, UpdatedAt = ? WHERE Id = ?`,
    )
      .bind(
        body.title,
        body.content,
        body.shortDescription ?? null,
        body.category ?? null,
        body.publishedDate || existing.PublishedDate || now,
        body.authorName ?? null,
        body.authorId ?? null,
        body.eventDate ?? null,
        body.eventLocation ?? null,
        body.imageUrl ?? null,
        now,
        id,
      )
      .run();
    return c.json(ok(null, "News updated successfully"));
  })
  .delete("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const existing = await c.env.DB.prepare("SELECT Id FROM News WHERE Id = ?").bind(id).first();
    if (!existing) return failJson(c, 404, "News not found");
    const linked = await c.env.DB.prepare("SELECT Id FROM Publication WHERE NewsId = ? LIMIT 1").bind(id).first();
    if (linked) return failJson(c, 400, "Cannot delete news as it is linked to publications");
    await c.env.DB.prepare("DELETE FROM News WHERE Id = ?").bind(id).run();
    return c.json(ok(null, "News deleted successfully"));
  });
