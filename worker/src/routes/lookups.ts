import { Hono } from "hono";
import { z } from "zod";
import type { AppEnv } from "../lib/types";
import { failJson, ok } from "../lib/result";
import { timestamp, uniqueSlug } from "../lib/db";
import { readJson } from "../lib/validate";
import { requireAuth } from "../lib/auth";


const productBody = z.object({ title: z.string().trim().min(1), productUrl: z.string().nullish(), description: z.string().nullish() });
const publicationTypeBody = z.object({ typeName: z.string().trim().min(1), description: z.string().nullish() });
const newsCategoryBody = z.object({ name: z.string().trim().min(1), slug: z.string().trim().min(1), description: z.string().nullish() });

export const productRoutes = new Hono<AppEnv>()
  .get("/", async (c) => {
    const rows = await c.env.DB.prepare(
      "SELECT * FROM Product ORDER BY CreatedAt DESC",
    ).all<any>();
    return c.json(
      ok(
        (rows.results ?? []).map((p) => ({
          id: p.Id,
          slug: p.Slug,
          title: p.Title,
          productUrl: p.ProductUrl,
          description: p.Description,
          createdAt: p.CreatedAt,
        })),
        "Products retrieved successfully",
      ),
    );
  })
  .get("/:id", async (c) => {
    const id = c.req.param("id");
    const row = await c.env.DB.prepare("SELECT * FROM Product WHERE Id = ? OR Slug = ?")
      .bind(id, id)
      .first<any>();
    if (!row) return failJson(c, 404, "Product not found");
    return c.json(
      ok(
        {
          id: row.Id,
          slug: row.Slug,
          title: row.Title,
          productUrl: row.ProductUrl,
          description: row.Description,
          createdAt: row.CreatedAt,
        },
        "Product retrieved successfully",
      ),
    );
  })
  .post("/", requireAuth, async (c) => {
    const body = await readJson(c, productBody);
    const id = crypto.randomUUID();
    const slug = await uniqueSlug(c.env.DB, "Product", body.title ?? "");
    await c.env.DB.prepare(
      "INSERT INTO Product (Id, Title, ProductUrl, Description, CreatedAt, Slug) VALUES (?, ?, ?, ?, ?, ?)",
    )
      .bind(id, body.title ?? null, body.productUrl ?? null, body.description ?? null, timestamp(), slug)
      .run();
    return c.json(ok(id, "Product created successfully", 201));
  })
  .put("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const exists = await c.env.DB.prepare("SELECT Id FROM Product WHERE Id = ?")
      .bind(id)
      .first();
    if (!exists) return failJson(c, 404, "Product not found");
    const body = await readJson(c, productBody);
    await c.env.DB.prepare(
      "UPDATE Product SET Title = ?, ProductUrl = ?, Description = ? WHERE Id = ?",
    )
      .bind(body.title ?? null, body.productUrl ?? null, body.description ?? null, id)
      .run();
    return c.json(ok(null, "Product updated successfully"));
  })
  .delete("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const exists = await c.env.DB.prepare("SELECT Id FROM Product WHERE Id = ?")
      .bind(id)
      .first();
    if (!exists) return failJson(c, 404, "Product not found");
    await c.env.DB.prepare("DELETE FROM Product WHERE Id = ?").bind(id).run();
    return c.json(ok(null, "Product deleted successfully"));
  });

export const publicationTypeRoutes = new Hono<AppEnv>()
  .get("/", async (c) => {
    const rows = await c.env.DB.prepare(
      "SELECT * FROM PublicationType ORDER BY TypeName ASC",
    ).all<any>();
    return c.json(
      ok(
        (rows.results ?? []).map((r) => ({
          id: r.Id,
          typeName: r.TypeName,
          description: r.Description,
          createdAt: r.CreatedAt,
          updatedAt: r.UpdatedAt,
        })),
        "Publication types retrieved successfully",
      ),
    );
  })
  .get("/name/:typeName", async (c) => {
    const row = await c.env.DB.prepare(
      "SELECT * FROM PublicationType WHERE TypeName = ?",
    )
      .bind(c.req.param("typeName"))
      .first<any>();
    if (!row) return failJson(c, 404, "Publication type not found");
    return c.json(
      ok({
        id: row.Id,
        typeName: row.TypeName,
        description: row.Description,
        createdAt: row.CreatedAt,
        updatedAt: row.UpdatedAt,
      }),
    );
  })
  .get("/:id", async (c) => {
    const row = await c.env.DB.prepare("SELECT * FROM PublicationType WHERE Id = ?")
      .bind(c.req.param("id"))
      .first<any>();
    if (!row) return failJson(c, 404, "Publication type not found");
    return c.json(
      ok({
        id: row.Id,
        typeName: row.TypeName,
        description: row.Description,
        createdAt: row.CreatedAt,
        updatedAt: row.UpdatedAt,
      }),
    );
  })
  .post("/", requireAuth, async (c) => {
    const body = await readJson(c, publicationTypeBody);
    const id = crypto.randomUUID();
    await c.env.DB.prepare(
      "INSERT INTO PublicationType (Id, TypeName, Description, CreatedAt) VALUES (?, ?, ?, ?)",
    )
      .bind(id, body.typeName, body.description ?? null, timestamp())
      .run();
    return c.json(ok(id, "Publication type created successfully", 201));
  })
  .put("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const exists = await c.env.DB.prepare("SELECT Id FROM PublicationType WHERE Id = ?")
      .bind(id)
      .first();
    if (!exists) return failJson(c, 404, "Publication type not found");
    const body = await readJson(c, publicationTypeBody);
    await c.env.DB.prepare(
      "UPDATE PublicationType SET TypeName = ?, Description = ?, UpdatedAt = ? WHERE Id = ?",
    )
      .bind(body.typeName, body.description ?? null, timestamp(), id)
      .run();
    return c.json(ok(null, "Publication type updated successfully"));
  })
  .delete("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const exists = await c.env.DB.prepare("SELECT Id FROM PublicationType WHERE Id = ?")
      .bind(id)
      .first();
    if (!exists) return failJson(c, 404, "Publication type not found");
    await c.env.DB.prepare("DELETE FROM PublicationType WHERE Id = ?").bind(id).run();
    return c.json(ok(null, "Publication type deleted successfully"));
  });

export const newsCategoryRoutes = new Hono<AppEnv>()
  .get("/", async (c) => {
    const rows = await c.env.DB.prepare(
      "SELECT * FROM NewsCategory ORDER BY Name ASC",
    ).all<any>();
    return c.json(
      ok(
        (rows.results ?? []).map((r) => ({
          id: r.Id,
          name: r.Name,
          slug: r.Slug,
          description: r.Description,
          createdAt: r.CreatedAt,
          updatedAt: r.UpdatedAt,
        })),
        "Categories retrieved successfully",
      ),
    );
  })
  .get("/slug/:slug", async (c) => {
    const row = await c.env.DB.prepare("SELECT * FROM NewsCategory WHERE Slug = ?")
      .bind(c.req.param("slug"))
      .first<any>();
    if (!row) return failJson(c, 404, "Category not found");
    return c.json(
      ok({
        id: row.Id,
        name: row.Name,
        slug: row.Slug,
        description: row.Description,
        createdAt: row.CreatedAt,
        updatedAt: row.UpdatedAt,
      }),
    );
  })
  .get("/name/:name", async (c) => {
    const row = await c.env.DB.prepare("SELECT * FROM NewsCategory WHERE Name = ?")
      .bind(c.req.param("name"))
      .first<any>();
    if (!row) return failJson(c, 404, "Category not found");
    return c.json(
      ok({
        id: row.Id,
        name: row.Name,
        slug: row.Slug,
        description: row.Description,
        createdAt: row.CreatedAt,
        updatedAt: row.UpdatedAt,
      }),
    );
  })
  .get("/:id", async (c) => {
    const row = await c.env.DB.prepare("SELECT * FROM NewsCategory WHERE Id = ?")
      .bind(c.req.param("id"))
      .first<any>();
    if (!row) return failJson(c, 404, "Category not found");
    return c.json(
      ok({
        id: row.Id,
        name: row.Name,
        slug: row.Slug,
        description: row.Description,
        createdAt: row.CreatedAt,
        updatedAt: row.UpdatedAt,
      }),
    );
  })
  .post("/", requireAuth, async (c) => {
    const body = await readJson(c, newsCategoryBody);
    const id = crypto.randomUUID();
    await c.env.DB.prepare(
      "INSERT INTO NewsCategory (Id, Name, Slug, Description, CreatedAt) VALUES (?, ?, ?, ?, ?)",
    )
      .bind(id, body.name, body.slug, body.description ?? null, timestamp())
      .run();
    return c.json(ok(id, "Category created successfully", 201));
  })
  .put("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const exists = await c.env.DB.prepare("SELECT Id FROM NewsCategory WHERE Id = ?")
      .bind(id)
      .first();
    if (!exists) return failJson(c, 404, "Category not found");
    const body = await readJson(c, newsCategoryBody);
    await c.env.DB.prepare(
      "UPDATE NewsCategory SET Name = ?, Slug = ?, Description = ?, UpdatedAt = ? WHERE Id = ?",
    )
      .bind(body.name, body.slug, body.description ?? null, timestamp(), id)
      .run();
    return c.json(ok(null, "Category updated successfully"));
  })
  .delete("/:id", requireAuth, async (c) => {
    const id = c.req.param("id");
    const exists = await c.env.DB.prepare("SELECT Id FROM NewsCategory WHERE Id = ?")
      .bind(id)
      .first();
    if (!exists) return failJson(c, 404, "Category not found");
    await c.env.DB.prepare("DELETE FROM NewsCategory WHERE Id = ?").bind(id).run();
    return c.json(ok(null, "Category deleted successfully"));
  });
