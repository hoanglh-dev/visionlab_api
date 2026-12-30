import { generateSlug, isUuid } from "./slug";

// Only these tables are interpolated into SQL, and callers pass literals.
export type SlugTable = "Member" | "News" | "Publication" | "Product";

// Matches the "YYYY-MM-DD HH:MM:SS" format SQLite uses.
export const timestamp = () =>
  new Date().toISOString().slice(0, 19).replace("T", " ");

// D1 caps bound parameters per query at 100.
const MAX_BOUND_PARAMS = 100;

// Splits an id list so each `IN (...)` query stays under D1's bound-parameter cap.
export function chunk<T>(items: T[], size = MAX_BOUND_PARAMS - 10): T[][] {
  const parts: T[][] = [];
  for (let i = 0; i < items.length; i += size) {
    parts.push(items.slice(i, i + size));
  }
  return parts;
}

export async function uniqueSlug(db: D1Database, table: SlugTable, title: string) {
  const base = generateSlug(title);
  let slug = base;
  let suffix = 2;
  while (await db.prepare(`SELECT 1 FROM ${table} WHERE Slug = ?`).bind(slug).first()) {
    slug = `${base}-${suffix++}`;
  }
  return slug;
}

export async function resolveBySlugOrId<T>(
  db: D1Database,
  table: SlugTable,
  idOrSlug: string,
): Promise<T | null> {
  if (isUuid(idOrSlug)) {
    const row = await db.prepare(`SELECT * FROM ${table} WHERE Id = ?`).bind(idOrSlug).first<T>();
    if (row) return row;
  }
  return db.prepare(`SELECT * FROM ${table} WHERE Slug = ?`).bind(idOrSlug).first<T>();
}
