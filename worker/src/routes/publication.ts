import { Hono } from "hono";
import { z } from "zod";
import type { AppEnv } from "../lib/types";
import { failJson, ok } from "../lib/result";
import { isUuid } from "../lib/slug";
import { chunk, timestamp, uniqueSlug } from "../lib/db";
import { readJson } from "../lib/validate";
import { requireAuth } from "../lib/auth";

const publicationBody = z.object({
  title: z.string().trim().min(1),
  code: z.string().nullish(),
  doi: z.string().nullish(),
  authors: z.string(),
  conference: z.string().nullish(),
  conferenceFullName: z.string().nullish(),
  conferenceYear: z.union([z.number(), z.string()]).nullish(),
  publicationTypeId: z.string().min(1),
  publishedDate: z.string().nullish(),
  abstract: z.string().nullish(),
  paperUrl: z.string().nullish(),
  codeUrl: z.string().nullish(),
  newsId: z.string().nullish(),
  keywords: z.array(z.string()).nullish(),
  authorDetails: z.array(z.record(z.string(), z.any())).nullish(),
});
import { loadMemberDetails } from "./member";

type PublicationRow = {
  Id: string;
  Code: string | null;
  Doi: string | null;
  Title: string;
  Authors: string;
  Conference: string | null;
  ConferenceFullName: string | null;
  ConferenceYear: number | null;
  PublicationTypeId: string;
  PublicationTypeName: string | null;
  PublishedDate: string | null;
  Abstract: string | null;
  PaperUrl: string | null;
  CodeUrl: string | null;
  NewsId: string | null;
  CreatedAt: string | null;
  UpdatedAt: string | null;
  Slug: string | null;
};

const TYPE_ORDER = [
  "International journal",
  "International conferences",
  "Domestic journal",
  "Domestic conferences",
];

const baseSelect = `
  SELECT p.*, pt.TypeName AS PublicationTypeName
  FROM Publication p
  LEFT JOIN PublicationType pt ON pt.Id = p.PublicationTypeId
`;

async function enrich(db: D1Database, rows: PublicationRow[]) {
  if (!rows.length) return [];
  const ids = rows.map((row) => row.Id);
  const authorRows: any[] = [];
  const keywordRows: { PublicationId: string; KeywordName: string }[] = [];
  for (const part of chunk(ids)) {
    const placeholders = part.map(() => "?").join(",");
    const [authors, keywords] = await Promise.all([
      db
        .prepare(
          `SELECT par.PublicationId, par.MemberId, par.AuthorOrder,
                  par.IsCorrespondingAuthor, par.IsEqualContribution,
                  m.FullName, m.Email, m.MemberType, m.ProfileImageUrl
           FROM PublicationAuthorRelation par
           JOIN Member m ON m.Id = par.MemberId
           WHERE par.PublicationId IN (${placeholders})
           ORDER BY par.AuthorOrder ASC`,
        )
        .bind(...part)
        .all<any>(),
      db
        .prepare(
          `SELECT pkr.PublicationId, pk.KeywordName
           FROM PublicationKeywordRelation pkr
           JOIN PublicationKeyword pk ON pk.Id = pkr.KeywordId
           WHERE pkr.PublicationId IN (${placeholders})`,
        )
        .bind(...part)
        .all<{ PublicationId: string; KeywordName: string }>(),
    ]);
    authorRows.push(...(authors.results ?? []));
    keywordRows.push(...(keywords.results ?? []));
  }

  const details = await loadMemberDetails(
    db,
    authorRows.map((row) => row.MemberId as string),
  );

  const authorsByPublication = new Map<string, any[]>();
  for (const row of authorRows) {
    const list = authorsByPublication.get(row.PublicationId) ?? [];
    list.push({
      memberId: row.MemberId,
      fullName: row.FullName,
      email: row.Email,
      memberType: row.MemberType,
      profileImageUrl: row.ProfileImageUrl,
      authorOrder: row.AuthorOrder,
      isCorrespondingAuthor: Boolean(row.IsCorrespondingAuthor),
      isEqualContribution: Boolean(row.IsEqualContribution),
      faculty: details.faculty.get(row.MemberId)
        ? {
            title: details.faculty.get(row.MemberId)!.Title,
            department: details.faculty.get(row.MemberId)!.Department,
            university: details.faculty.get(row.MemberId)!.University,
            address: details.faculty.get(row.MemberId)!.Address,
            phone: details.faculty.get(row.MemberId)!.Phone,
            fax: details.faculty.get(row.MemberId)!.Fax,
            scholarProfileUrl: details.faculty.get(row.MemberId)!.ScholarProfileUrl,
          }
        : null,
      student: details.students.get(row.MemberId)
        ? {
            studentType: details.students.get(row.MemberId)!.StudentType,
            education: details.students.get(row.MemberId)!.Education,
            currentUniversity: details.students.get(row.MemberId)!.CurrentUniversity,
            department: details.students.get(row.MemberId)!.Department,
          }
        : null,
      alumnus: details.alumni.get(row.MemberId)
        ? {
            graduationType: details.alumni.get(row.MemberId)!.GraduationType,
            graduationDate: details.alumni.get(row.MemberId)!.GraduationDate,
            currentAffiliation: details.alumni.get(row.MemberId)!.CurrentAffiliation,
            education: details.alumni.get(row.MemberId)!.Education,
          }
        : null,
    });
    authorsByPublication.set(row.PublicationId, list);
  }

  const keywordsByPublication = new Map<string, string[]>();
  for (const row of keywordRows) {
    const list = keywordsByPublication.get(row.PublicationId) ?? [];
    list.push(row.KeywordName);
    keywordsByPublication.set(row.PublicationId, list);
  }

  return rows.map((row) => ({
    id: row.Id,
    slug: row.Slug,
    code: row.Code,
    doi: row.Doi ?? row.Code,
    title: row.Title,
    authors: row.Authors,
    conference: row.Conference,
    conferenceFullName: row.ConferenceFullName,
    conferenceYear: row.ConferenceYear,
    publicationTypeId: row.PublicationTypeId,
    publicationTypeName: row.PublicationTypeName,
    publishedDate: row.PublishedDate,
    abstract: row.Abstract,
    paperUrl: row.PaperUrl,
    codeUrl: row.CodeUrl,
    newsId: row.NewsId,
    createdAt: row.CreatedAt,
    updatedAt: row.UpdatedAt,
    authorDetails: authorsByPublication.get(row.Id) ?? [],
    keywords: keywordsByPublication.get(row.Id) ?? [],
  }));
}

function groupByYearAndType(items: any[]) {
  const byYear = new Map<number, Map<string, any[]>>();
  for (const item of items) {
    const year = item.publishedDate
      ? Number(String(item.publishedDate).slice(0, 4))
      : -1;
    const type = item.publicationTypeName ?? "Other";
    if (!byYear.has(year)) byYear.set(year, new Map());
    const types = byYear.get(year)!;
    const list = types.get(type) ?? [];
    list.push(item);
    types.set(type, list);
  }

  return Array.from(byYear.entries())
    .sort((a, b) => b[0] - a[0])
    .map(([year, types]) => {
      const ordered: Record<string, any[]> = {};
      for (const type of TYPE_ORDER) {
        if (types.has(type)) ordered[type] = types.get(type)!.sort((a, b) => a.title.localeCompare(b.title));
      }
      for (const [type, list] of types.entries()) {
        if (!ordered[type]) ordered[type] = list.sort((a, b) => a.title.localeCompare(b.title));
      }
      return { key: year, value: ordered };
    });
}

export const publicationRoutes = new Hono<AppEnv>()
  .get("/", async (c) => {
    const typeName = c.req.query("publicationTypeName") ?? "";
    const keyword = c.req.query("keyword")?.trim() ?? "";
    const year = c.req.query("year") ? Number(c.req.query("year")) : null;

    const conditions: string[] = [];
    const params: unknown[] = [];
    if (typeName) {
      conditions.push("pt.TypeName LIKE ?");
      params.push(`%${typeName}%`);
    }
    if (keyword) {
      conditions.push(
        "(p.Title LIKE ? OR p.Abstract LIKE ? OR p.Authors LIKE ? OR EXISTS (SELECT 1 FROM PublicationKeywordRelation pkr JOIN PublicationKeyword pk ON pk.Id = pkr.KeywordId WHERE pkr.PublicationId = p.Id AND pk.KeywordName LIKE ?))",
      );
      params.push(`%${keyword}%`, `%${keyword}%`, `%${keyword}%`, `%${keyword}%`);
    }
    if (year !== null && Number.isFinite(year)) {
      conditions.push("CAST(strftime('%Y', p.PublishedDate) AS INTEGER) = ?");
      params.push(year);
    }
    const where = conditions.length ? `WHERE ${conditions.join(" AND ")}` : "";
    const rows = await c.env.DB.prepare(
      `${baseSelect} ${where} ORDER BY p.PublishedDate DESC`,
    )
      .bind(...params)
      .all<PublicationRow>();
    const items = await enrich(c.env.DB, rows.results ?? []);
    return c.json(ok(groupByYearAndType(items), "Publications retrieved successfully"));
  })
  .get("/recent", async (c) => {
    const limit = Math.min(20, Math.max(1, Number(c.req.query("limit")) || 3));
    const rows = await c.env.DB.prepare(
      `${baseSelect} ORDER BY p.PublishedDate DESC, p.Title ASC LIMIT ?`,
    )
      .bind(limit)
      .all<PublicationRow>();
    const totalRow = await c.env.DB.prepare(
      "SELECT COUNT(*) AS total FROM Publication",
    ).first<{ total: number }>();
    const items = await enrich(c.env.DB, rows.results ?? []);
    return c.json(
      ok(
        { total: totalRow?.total ?? items.length, items },
        "Recent publications retrieved successfully",
      ),
    );
  })
  .get("/type/:typeId", async (c) => {
    const rows = await c.env.DB.prepare(
      `${baseSelect} WHERE p.PublicationTypeId = ? ORDER BY p.PublishedDate DESC`,
    )
      .bind(c.req.param("typeId"))
      .all<PublicationRow>();
    return c.json(
      ok(await enrich(c.env.DB, rows.results ?? []), "Publications retrieved successfully"),
    );
  })
  .get("/author/:memberId", async (c) => {
    const rows = await c.env.DB.prepare(
      `${baseSelect} WHERE EXISTS (SELECT 1 FROM PublicationAuthorRelation par WHERE par.PublicationId = p.Id AND par.MemberId = ?) ORDER BY p.PublishedDate DESC`,
    )
      .bind(c.req.param("memberId"))
      .all<PublicationRow>();
    return c.json(
      ok(await enrich(c.env.DB, rows.results ?? []), "Publications retrieved successfully"),
    );
  })
  .get("/keyword/:keyword", async (c) => {
    const keyword = c.req.param("keyword");
    const rows = await c.env.DB.prepare(
      `${baseSelect} WHERE EXISTS (SELECT 1 FROM PublicationKeywordRelation pkr JOIN PublicationKeyword pk ON pk.Id = pkr.KeywordId WHERE pkr.PublicationId = p.Id AND pk.KeywordName LIKE ?) ORDER BY p.PublishedDate DESC`,
    )
      .bind(`%${keyword}%`)
      .all<PublicationRow>();
    return c.json(
      ok(await enrich(c.env.DB, rows.results ?? []), "Publications retrieved successfully"),
    );
  })
  .get("/:id", async (c) => {
    const idOrSlug = c.req.param("id");
    let row: PublicationRow | null = null;
    if (isUuid(idOrSlug)) {
      row = await c.env.DB.prepare(`${baseSelect} WHERE p.Id = ?`)
        .bind(idOrSlug)
        .first<PublicationRow>();
    }
    if (!row) {
      row = await c.env.DB.prepare(`${baseSelect} WHERE p.Slug = ?`)
        .bind(idOrSlug)
        .first<PublicationRow>();
    }
    if (!row) return failJson(c, 404, "Publication not found");
    const [item] = await enrich(c.env.DB, [row]);
    return c.json(
      ok(
        {
          id: item.id,
          slug: item.slug,
          title: item.title,
          authors: item.authors,
          conference: item.conference,
          conferenceFullName: item.conferenceFullName,
          conferenceYear: item.conferenceYear,
          publicationTypeName: item.publicationTypeName,
          publishedDate: item.publishedDate,
          abstract: item.abstract,
          doi: item.doi,
          url: item.paperUrl,
          keywords: item.keywords,
          authorsDetail: item.authorDetails,
          createdAt: item.createdAt,
          updatedAt: item.updatedAt,
        },
        "Publication retrieved successfully",
      ),
    );
  })
  .post("/", requireAuth, async (c) => {
    const body = await readJson(c, publicationBody);
    const db = c.env.DB;
    const id = crypto.randomUUID();
    const slug = await uniqueSlug(db, "Publication", body.title);
    const now = timestamp();
    const statements: D1PreparedStatement[] = [
      db.prepare(
        `INSERT INTO Publication (Id, Code, Doi, Title, Slug, Authors, Conference, ConferenceFullName, ConferenceYear, PublicationTypeId, PublishedDate, Abstract, PaperUrl, CodeUrl, NewsId, CreatedAt)
         VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)`,
      ).bind(
        id,
        body.code ?? null,
        body.doi ?? null,
        body.title,
        slug,
        body.authors,
        body.conference ?? null,
        body.conferenceFullName ?? null,
        body.conferenceYear ?? null,
        body.publicationTypeId,
        body.publishedDate ?? null,
        body.abstract ?? null,
        body.paperUrl ?? null,
        body.codeUrl ?? null,
        body.newsId ?? null,
        now,
      ),
    ];
    await appendRelations(db, statements, id, body);
    await db.batch(statements);
    return c.json(ok(id, "Publication created successfully", 201));
  })
  .put("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const body = await readJson(c, publicationBody);
    const db = c.env.DB;
    const existing = await db.prepare("SELECT Id FROM Publication WHERE Id = ?").bind(id).first();
    if (!existing) return failJson(c, 404, "Publication not found");
    const now = timestamp();
    const statements: D1PreparedStatement[] = [
      db.prepare(
        `UPDATE Publication SET Code = ?, Doi = ?, Title = ?, Authors = ?, Conference = ?, ConferenceFullName = ?, ConferenceYear = ?, PublicationTypeId = ?, PublishedDate = ?, Abstract = ?, PaperUrl = ?, CodeUrl = ?, NewsId = ?, UpdatedAt = ? WHERE Id = ?`,
      ).bind(
        body.code ?? null,
        body.doi ?? null,
        body.title,
        body.authors,
        body.conference ?? null,
        body.conferenceFullName ?? null,
        body.conferenceYear ?? null,
        body.publicationTypeId,
        body.publishedDate ?? null,
        body.abstract ?? null,
        body.paperUrl ?? null,
        body.codeUrl ?? null,
        body.newsId ?? null,
        now,
        id,
      ),
      db.prepare("DELETE FROM PublicationAuthorRelation WHERE PublicationId = ?").bind(id),
      db.prepare("DELETE FROM PublicationKeywordRelation WHERE PublicationId = ?").bind(id),
    ];
    await appendRelations(db, statements, id, body);
    await db.batch(statements);
    return c.json(ok(null, "Publication updated successfully"));
  })
  .delete("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const existing = await c.env.DB.prepare("SELECT Id FROM Publication WHERE Id = ?").bind(id).first();
    if (!existing) return failJson(c, 404, "Publication not found");
    await c.env.DB.batch([
      c.env.DB.prepare("DELETE FROM PublicationAuthorRelation WHERE PublicationId = ?").bind(id),
      c.env.DB.prepare("DELETE FROM PublicationKeywordRelation WHERE PublicationId = ?").bind(id),
      c.env.DB.prepare("DELETE FROM Publication WHERE Id = ?").bind(id),
    ]);
    return c.json(ok(null, "Publication deleted successfully"));
  });

async function appendRelations(
  db: D1Database,
  statements: D1PreparedStatement[],
  publicationId: string,
  body: any,
) {
  for (const author of body.authorDetails ?? []) {
    statements.push(
      db.prepare(
        `INSERT INTO PublicationAuthorRelation (PublicationId, MemberId, AuthorOrder, IsCorrespondingAuthor, IsEqualContribution)
         VALUES (?, ?, ?, ?, ?)`,
      ).bind(
        publicationId,
        author.memberId,
        author.authorOrder ?? 0,
        author.isCorrespondingAuthor ? 1 : 0,
        author.isEqualContribution ? 1 : 0,
      ),
    );
  }

  const unique = Array.from(
    new Set(
      (body.keywords ?? [])
        .map((keyword: string) => String(keyword).toLowerCase().trim())
        .filter(Boolean),
    ),
  );
  for (const keyword of unique) {
    let row = await db
      .prepare("SELECT Id FROM PublicationKeyword WHERE lower(KeywordName) = ?")
      .bind(keyword)
      .first<{ Id: string }>();
    if (!row) {
      const keywordId = crypto.randomUUID();
      statements.push(
        db
          .prepare("INSERT INTO PublicationKeyword (Id, KeywordName, CreatedAt) VALUES (?, ?, ?)")
          .bind(keywordId, keyword, timestamp()),
      );
      row = { Id: keywordId };
    }
    statements.push(
      db
        .prepare(
          "INSERT INTO PublicationKeywordRelation (PublicationId, KeywordId) VALUES (?, ?)",
        )
        .bind(publicationId, row.Id),
    );
  }
}
