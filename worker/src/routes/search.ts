import { Hono } from "hono";
import type { AppEnv } from "../lib/types";
import { failJson, ok } from "../lib/result";
import { loadMemberDetails } from "./member";

export const searchRoutes = new Hono<AppEnv>().get("/", async (c) => {
  const keyword = c.req.query("keyword")?.trim() ?? "";
  if (!keyword) return failJson(c, 400, "Search keyword is required");
  const like = `%${keyword}%`;
  const db = c.env.DB;

  const [pubRows, memberRows, newsRows] = await Promise.all([
    db
      .prepare(
        `SELECT p.*, pt.TypeName AS PublicationTypeName
         FROM Publication p LEFT JOIN PublicationType pt ON pt.Id = p.PublicationTypeId
         WHERE p.Title LIKE ? OR p.Abstract LIKE ? OR p.Authors LIKE ?
            OR EXISTS (SELECT 1 FROM PublicationKeywordRelation pkr JOIN PublicationKeyword pk ON pk.Id = pkr.KeywordId WHERE pkr.PublicationId = p.Id AND pk.KeywordName LIKE ?)
         ORDER BY p.PublishedDate DESC`,
      )
      .bind(like, like, like, like)
      .all<any>(),
    db
      .prepare(
        "SELECT * FROM Member WHERE FullName LIKE ? OR Email LIKE ? OR ResearchInterests LIKE ? ORDER BY FullName ASC",
      )
      .bind(like, like, like)
      .all<any>(),
    db
      .prepare(
        "SELECT * FROM News WHERE Title LIKE ? OR Content LIKE ? OR ShortDescription LIKE ? ORDER BY CreatedAt DESC",
      )
      .bind(like, like, like)
      .all<any>(),
  ]);

  const publicationIds = (pubRows.results ?? []).map((p) => p.Id);
  let keywordMap = new Map<string, string[]>();
  if (publicationIds.length) {
    const ph = publicationIds.map(() => "?").join(",");
    const kw = await db
      .prepare(
        `SELECT pkr.PublicationId, pk.KeywordName FROM PublicationKeywordRelation pkr
         JOIN PublicationKeyword pk ON pk.Id = pkr.KeywordId
         WHERE pkr.PublicationId IN (${ph})`,
      )
      .bind(...publicationIds)
      .all<{ PublicationId: string; KeywordName: string }>();
    keywordMap = (kw.results ?? []).reduce((acc, row) => {
      const list = acc.get(row.PublicationId) ?? [];
      list.push(row.KeywordName);
      acc.set(row.PublicationId, list);
      return acc;
    }, new Map<string, string[]>());
  }

  const newsIds = (newsRows.results ?? []).map((n) => n.Id);
  let categoriesMap = new Map<string, string[]>();
  if (newsIds.length) {
    const ph = newsIds.map(() => "?").join(",");
    const cats = await db
      .prepare(
        `SELECT ncr.NewsId, c.Name FROM NewsCategoryRelation ncr
         JOIN NewsCategory c ON c.Id = ncr.CategoryId WHERE ncr.NewsId IN (${ph})`,
      )
      .bind(...newsIds)
      .all<{ NewsId: string; Name: string }>();
    categoriesMap = (cats.results ?? []).reduce((acc, row) => {
      const list = acc.get(row.NewsId) ?? [];
      list.push(row.Name);
      acc.set(row.NewsId, list);
      return acc;
    }, new Map<string, string[]>());
  }

  const details = await loadMemberDetails(db, (memberRows.results ?? []).map((m) => m.Id));
  const members = (memberRows.results ?? []).map((m) => ({
    id: m.Id,
    fullName: m.FullName,
    email: m.Email,
    memberType: m.MemberType,
    researchInterests: m.ResearchInterests,
    profileImageUrl: m.ProfileImageUrl,
    faculty: details.faculty.get(m.Id)
      ? {
          title: details.faculty.get(m.Id)!.Title,
          department: details.faculty.get(m.Id)!.Department,
          university: details.faculty.get(m.Id)!.University,
          address: details.faculty.get(m.Id)!.Address,
          phone: details.faculty.get(m.Id)!.Phone,
          fax: details.faculty.get(m.Id)!.Fax,
          scholarProfileUrl: details.faculty.get(m.Id)!.ScholarProfileUrl,
        }
      : null,
    student: details.students.get(m.Id)
      ? {
          studentType: details.students.get(m.Id)!.StudentType,
          education: details.students.get(m.Id)!.Education,
          currentUniversity: details.students.get(m.Id)!.CurrentUniversity,
          department: details.students.get(m.Id)!.Department,
        }
      : null,
    alumnus: details.alumni.get(m.Id)
      ? {
          graduationType: details.alumni.get(m.Id)!.GraduationType,
          graduationDate: details.alumni.get(m.Id)!.GraduationDate,
          currentAffiliation: details.alumni.get(m.Id)!.CurrentAffiliation,
          education: details.alumni.get(m.Id)!.Education,
        }
      : null,
  }));

  return c.json(
    ok(
      {
        publications: (pubRows.results ?? []).map((p) => ({
          id: p.Id,
          title: p.Title,
          authors: p.Authors,
          conference: p.Conference,
          conferenceYear: p.ConferenceYear,
          publicationTypeName: p.PublicationTypeName,
          publishedDate: p.PublishedDate,
          keywords: keywordMap.get(p.Id) ?? [],
        })),
        members,
        news: (newsRows.results ?? []).map((n) => ({
          id: n.Id,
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
          categories: categoriesMap.get(n.Id) ?? [],
        })),
      },
      "Search completed successfully",
    ),
  );
});
