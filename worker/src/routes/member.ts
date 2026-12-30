import { Hono } from "hono";
import { z } from "zod";
import type { AppEnv } from "../lib/types";
import { failJson, ok } from "../lib/result";
import { chunk, resolveBySlugOrId, timestamp, uniqueSlug } from "../lib/db";
import { readJson } from "../lib/validate";
import { requireAuth } from "../lib/auth";

const memberBody = z.object({
  fullName: z.string().trim().min(1),
  email: z.string().trim().nullish(),
  researchInterests: z.string().nullish(),
  profileImageUrl: z.string().nullish(),
  memberType: z.enum(["Student", "Faculty", "Alumni", "Other"]),
  facultyDetails: z.record(z.string(), z.any()).nullish(),
  studentDetails: z.record(z.string(), z.any()).nullish(),
  alumnusDetails: z.record(z.string(), z.any()).nullish(),
});

export type MemberRow = {
  Id: string;
  FullName: string;
  Email: string | null;
  ResearchInterests: string | null;
  ProfileImageUrl: string | null;
  MemberType: string;
  CreatedAt: string | null;
  UpdatedAt: string | null;
  Slug: string | null;
};

type FacultyRow = {
  Id: string;
  Title: string | null;
  Department: string | null;
  University: string | null;
  Address: string | null;
  Phone: string | null;
  Fax: string | null;
  ScholarProfileUrl: string | null;
};

type StudentRow = {
  Id: string;
  StudentType: string;
  Education: string | null;
  CurrentUniversity: string | null;
  Department: string | null;
};

type AlumniRow = {
  Id: string;
  GraduationType: string | null;
  GraduationDate: string | null;
  CurrentAffiliation: string | null;
  Education: string | null;
};

const facultyDto = (row?: FacultyRow | null) =>
  row
    ? {
        title: row.Title,
        department: row.Department,
        university: row.University,
        address: row.Address,
        phone: row.Phone,
        fax: row.Fax,
        scholarProfileUrl: row.ScholarProfileUrl,
      }
    : null;

const studentDto = (row?: StudentRow | null) =>
  row
    ? {
        studentType: row.StudentType,
        education: row.Education,
        currentUniversity: row.CurrentUniversity,
        department: row.Department,
      }
    : null;

const alumniDto = (row?: AlumniRow | null) =>
  row
    ? {
        graduationType: row.GraduationType,
        graduationDate: row.GraduationDate,
        currentAffiliation: row.CurrentAffiliation,
        education: row.Education,
      }
    : null;

export function mapMember(
  row: MemberRow,
  faculty?: FacultyRow | null,
  student?: StudentRow | null,
  alumnus?: AlumniRow | null,
) {
  return {
    id: row.Id,
    slug: row.Slug,
    fullName: row.FullName,
    email: row.Email,
    researchInterests: row.ResearchInterests,
    profileImageUrl: row.ProfileImageUrl,
    memberType: row.MemberType,
    createdAt: row.CreatedAt,
    updatedAt: row.UpdatedAt,
    ...(row.MemberType === "Faculty" ? { facultyDetails: facultyDto(faculty) } : {}),
    ...(row.MemberType === "Student" ? { studentDetails: studentDto(student) } : {}),
    ...(row.MemberType === "Alumni" ? { alumnusDetails: alumniDto(alumnus) } : {}),
  };
}

export async function loadMemberDetails(db: D1Database, memberIds: string[]) {
  const ids = [...new Set(memberIds.filter(Boolean))];
  if (!ids.length) {
    return {
      faculty: new Map<string, FacultyRow>(),
      students: new Map<string, StudentRow>(),
      alumni: new Map<string, AlumniRow>(),
    };
  }
  const faculty = new Map<string, FacultyRow>();
  const students = new Map<string, StudentRow>();
  const alumni = new Map<string, AlumniRow>();
  for (const part of chunk(ids)) {
    const placeholders = part.map(() => "?").join(",");
    const [f, s, a] = await Promise.all([
      db.prepare(`SELECT * FROM Faculty WHERE Id IN (${placeholders})`).bind(...part).all<FacultyRow>(),
      db.prepare(`SELECT * FROM Student WHERE Id IN (${placeholders})`).bind(...part).all<StudentRow>(),
      db.prepare(`SELECT * FROM Alumni WHERE Id IN (${placeholders})`).bind(...part).all<AlumniRow>(),
    ]);
    for (const r of f.results ?? []) faculty.set(r.Id, r);
    for (const r of s.results ?? []) students.set(r.Id, r);
    for (const r of a.results ?? []) alumni.set(r.Id, r);
  }
  return { faculty, students, alumni };
}

async function memberDetail(c: any, member: MemberRow) {
  const db = c.env.DB as D1Database;
  const [faculty, student, alumnus, publications, news] = await Promise.all([
    db.prepare("SELECT * FROM Faculty WHERE Id = ?").bind(member.Id).first<FacultyRow>(),
    db.prepare("SELECT * FROM Student WHERE Id = ?").bind(member.Id).first<StudentRow>(),
    db.prepare("SELECT * FROM Alumni WHERE Id = ?").bind(member.Id).first<AlumniRow>(),
    db
      .prepare(
        `SELECT p.*, pt.TypeName AS PublicationTypeName, par.AuthorOrder,
                par.IsCorrespondingAuthor, par.IsEqualContribution
         FROM PublicationAuthorRelation par
         JOIN Publication p ON p.Id = par.PublicationId
         LEFT JOIN PublicationType pt ON pt.Id = p.PublicationTypeId
         WHERE par.MemberId = ?
         ORDER BY p.PublishedDate DESC, p.Title ASC`,
      )
      .bind(member.Id)
      .all<any>(),
    db
      .prepare(
        `SELECT Id, Title, ShortDescription, PublishedDate, Category, ImageUrl
         FROM News WHERE AuthorId = ? ORDER BY PublishedDate DESC`,
      )
      .bind(member.Id)
      .all<any>(),
  ]);

  const publicationRows = publications.results ?? [];
  const keywordsByPublication = new Map<string, string[]>();
  for (const part of chunk(publicationRows.map((p) => p.Id as string))) {
    const placeholders = part.map(() => "?").join(",");
    const kw = await db
      .prepare(
        `SELECT pkr.PublicationId, pk.KeywordName
         FROM PublicationKeywordRelation pkr
         JOIN PublicationKeyword pk ON pk.Id = pkr.KeywordId
         WHERE pkr.PublicationId IN (${placeholders})`,
      )
      .bind(...part)
      .all<{ PublicationId: string; KeywordName: string }>();
    for (const row of kw.results ?? []) {
      const list = keywordsByPublication.get(row.PublicationId) ?? [];
      list.push(row.KeywordName);
      keywordsByPublication.set(row.PublicationId, list);
    }
  }

  return {
    id: member.Id,
    slug: member.Slug,
    fullName: member.FullName,
    email: member.Email,
    memberType: member.MemberType,
    researchInterests: member.ResearchInterests,
    profileImageUrl: member.ProfileImageUrl,
    createdAt: member.CreatedAt,
    updatedAt: member.UpdatedAt,
    faculty: facultyDto(faculty),
    student: studentDto(student),
    alumnus: alumniDto(alumnus),
    publications: publicationRows.map((p) => ({
      id: p.Id,
      title: p.Title,
      authors: p.Authors,
      conference: p.Conference,
      conferenceYear: p.ConferenceYear,
      publicationTypeName: p.PublicationTypeName,
      publishedDate: p.PublishedDate,
      authorOrder: p.AuthorOrder,
      isCorrespondingAuthor: Boolean(p.IsCorrespondingAuthor),
      isEqualContribution: Boolean(p.IsEqualContribution),
      keywords: keywordsByPublication.get(p.Id) ?? [],
    })),
    news: (news.results ?? []).map((n) => ({
      id: n.Id,
      title: n.Title,
      shortDescription: n.ShortDescription,
      publishedDate: n.PublishedDate,
      category: n.Category,
      imageUrl: n.ImageUrl,
    })),
  };
}

export const memberRoutes = new Hono<AppEnv>()
  .get("/", async (c) => {
    const memberType = c.req.query("memberType") ?? null;
    const keyword = c.req.query("keyword")?.trim() ?? "";

    const conditions: string[] = [];
    const params: unknown[] = [];
    if (memberType) {
      conditions.push("MemberType = ?");
      params.push(memberType);
    }
    if (keyword) {
      conditions.push(
        "(FullName LIKE ? OR Email LIKE ? OR ResearchInterests LIKE ?)",
      );
      params.push(`%${keyword}%`, `%${keyword}%`, `%${keyword}%`);
    }
    const where = conditions.length ? `WHERE ${conditions.join(" AND ")}` : "";
    const rows = await c.env.DB.prepare(
      `SELECT * FROM Member ${where} ORDER BY FullName ASC`,
    )
      .bind(...params)
      .all<MemberRow>();

    const details = await loadMemberDetails(c.env.DB, (rows.results ?? []).map((m) => m.Id));
    const members = (rows.results ?? []).map((m) =>
      mapMember(
        m,
        details.faculty.get(m.Id),
        details.students.get(m.Id),
        details.alumni.get(m.Id),
      ),
    );

    if (memberType === "Student") {
      const order = ["PostDoc", "Ph.D. Courses", "M.S. Courses", "Bachelor Courses"];
      const grouped: Record<string, unknown[]> = {};
      for (const key of order) {
        const list = members
          .filter((m: any) => m.studentDetails?.studentType === key)
          .sort((a: any, b: any) => a.fullName.localeCompare(b.fullName));
        if (list.length) grouped[key] = list;
      }
      for (const m of members as any[]) {
        const key = m.studentDetails?.studentType ?? "Other";
        if (!grouped[key]) grouped[key] = [];
        if (!order.includes(key)) grouped[key].push(m);
      }
      return c.json(ok(grouped, "Members retrieved successfully"));
    }

    if (memberType === "Alumni") {
      const grouped: Record<string, unknown[]> = {};
      const withoutDate: any[] = [];
      for (const m of members as any[]) {
        const date = m.alumnusDetails?.graduationDate;
        if (!date) {
          withoutDate.push(m);
          continue;
        }
        const year = String(new Date(date).getFullYear());
        (grouped[year] ||= []).push(m);
      }
      const sorted: Record<string, unknown[]> = {};
      Object.keys(grouped)
        .sort((a, b) => Number(b) - Number(a))
        .forEach((year) => {
          sorted[year] = grouped[year].sort((a: any, b: any) =>
            a.fullName.localeCompare(b.fullName),
          );
        });
      if (withoutDate.length) {
        sorted["-1"] = withoutDate.sort((a, b) => a.fullName.localeCompare(b.fullName));
      }
      return c.json(ok(sorted, "Members retrieved successfully"));
    }

    return c.json(ok(members, "Members retrieved successfully"));
  })
  .get("/type/:memberType", async (c) => {
    const memberType = c.req.param("memberType");
    const rows = await c.env.DB.prepare(
      "SELECT * FROM Member WHERE MemberType = ? ORDER BY FullName ASC",
    )
      .bind(memberType)
      .all<MemberRow>();
    const details = await loadMemberDetails(c.env.DB, (rows.results ?? []).map((m) => m.Id));
    const members = (rows.results ?? []).map((m) =>
      mapMember(
        m,
        details.faculty.get(m.Id),
        details.students.get(m.Id),
        details.alumni.get(m.Id),
      ),
    );
    return c.json(ok(members, "Members retrieved successfully"));
  })
  .get("/:id", async (c) => {
    const idOrSlug = c.req.param("id");
    const member = await resolveBySlugOrId<MemberRow>(c.env.DB, "Member", idOrSlug);
    if (!member) return failJson(c, 404, "Member not found");

    const data = await memberDetail(c, member);
    return c.json(ok(data, "Get member successfully"));
  })
  .post("/", requireAuth, async (c) => {
    const body = await readJson(c, memberBody);
    const db = c.env.DB;
    const id = crypto.randomUUID();
    const slug = await uniqueSlug(db, "Member", body.fullName);
    const now = timestamp();
    const statements = [
      db.prepare(
        `INSERT INTO Member (Id, FullName, Email, ResearchInterests, ProfileImageUrl, MemberType, CreatedAt, Slug)
         VALUES (?, ?, ?, ?, ?, ?, ?, ?)`,
      ).bind(id, body.fullName, body.email ?? null, body.researchInterests ?? null, body.profileImageUrl ?? null, body.memberType, now, slug),
    ];
    if (body.memberType === "Faculty" && body.facultyDetails) {
      const f = body.facultyDetails;
      statements.push(
        db.prepare(
          `INSERT INTO Faculty (Id, Title, Department, University, Address, Phone, Fax, ScholarProfileUrl)
           VALUES (?, ?, ?, ?, ?, ?, ?, ?)`,
        ).bind(id, f.title ?? null, f.department ?? null, f.university ?? null, f.address ?? null, f.phone ?? null, f.fax ?? null, f.scholarProfileUrl ?? null),
      );
    }
    if (body.memberType === "Student" && body.studentDetails) {
      const st = body.studentDetails;
      statements.push(
        db.prepare(
          `INSERT INTO Student (Id, StudentType, Education, CurrentUniversity, Department)
           VALUES (?, ?, ?, ?, ?)`,
        ).bind(id, st.studentType ?? "Ph.D. Courses", st.education ?? null, st.currentUniversity ?? null, st.department ?? null),
      );
    }
    if (body.memberType === "Alumni" && body.alumnusDetails) {
      const a = body.alumnusDetails;
      statements.push(
        db.prepare(
          `INSERT INTO Alumni (Id, GraduationType, GraduationDate, CurrentAffiliation, Education)
           VALUES (?, ?, ?, ?, ?)`,
        ).bind(id, a.graduationType ?? null, a.graduationDate ?? null, a.currentAffiliation ?? null, a.education ?? null),
      );
    }
    await db.batch(statements);
    return c.json(ok(id, "Member created successfully", 201));
  })
  .put("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const body = await readJson(c, memberBody);
    const db = c.env.DB;
    const existing = await db.prepare("SELECT Id FROM Member WHERE Id = ?").bind(id).first();
    if (!existing) return failJson(c, 404, "Member not found");
    const now = timestamp();
    const statements = [
      db.prepare(
        `UPDATE Member SET FullName = ?, Email = ?, ResearchInterests = ?, ProfileImageUrl = ?, MemberType = ?, UpdatedAt = ? WHERE Id = ?`,
      ).bind(body.fullName, body.email ?? null, body.researchInterests ?? null, body.profileImageUrl ?? null, body.memberType, now, id),
      db.prepare("DELETE FROM Faculty WHERE Id = ?").bind(id),
      db.prepare("DELETE FROM Student WHERE Id = ?").bind(id),
      db.prepare("DELETE FROM Alumni WHERE Id = ?").bind(id),
    ];
    if (body.memberType === "Faculty" && body.facultyDetails) {
      const f = body.facultyDetails;
      statements.push(
        db.prepare(
          `INSERT INTO Faculty (Id, Title, Department, University, Address, Phone, Fax, ScholarProfileUrl)
           VALUES (?, ?, ?, ?, ?, ?, ?, ?)`,
        ).bind(id, f.title ?? null, f.department ?? null, f.university ?? null, f.address ?? null, f.phone ?? null, f.fax ?? null, f.scholarProfileUrl ?? null),
      );
    }
    if (body.memberType === "Student" && body.studentDetails) {
      const st = body.studentDetails;
      statements.push(
        db.prepare(
          `INSERT INTO Student (Id, StudentType, Education, CurrentUniversity, Department)
           VALUES (?, ?, ?, ?, ?)`,
        ).bind(id, st.studentType ?? "Ph.D. Courses", st.education ?? null, st.currentUniversity ?? null, st.department ?? null),
      );
    }
    if (body.memberType === "Alumni" && body.alumnusDetails) {
      const a = body.alumnusDetails;
      statements.push(
        db.prepare(
          `INSERT INTO Alumni (Id, GraduationType, GraduationDate, CurrentAffiliation, Education)
           VALUES (?, ?, ?, ?, ?)`,
        ).bind(id, a.graduationType ?? null, a.graduationDate ?? null, a.currentAffiliation ?? null, a.education ?? null),
      );
    }
    await db.batch(statements);
    return c.json(ok(null, "Member updated successfully"));
  })
  .delete("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const existing = await c.env.DB.prepare("SELECT Id FROM Member WHERE Id = ?").bind(id).first();
    if (!existing) return failJson(c, 404, "Member not found");
    await c.env.DB.batch([
      c.env.DB.prepare("DELETE FROM Faculty WHERE Id = ?").bind(id),
      c.env.DB.prepare("DELETE FROM Student WHERE Id = ?").bind(id),
      c.env.DB.prepare("DELETE FROM Alumni WHERE Id = ?").bind(id),
      c.env.DB.prepare("DELETE FROM Member WHERE Id = ?").bind(id),
    ]);
    return c.json(ok(null, "Member deleted successfully"));
  });
