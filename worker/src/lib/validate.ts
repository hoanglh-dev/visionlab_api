import type { z } from "zod";

type JsonRequest = {
  req: { json: () => Promise<unknown> };
};

// Parses the body with a zod schema; a ZodError becomes a 400 in onError.
export async function readJson<S extends z.ZodTypeAny>(
  c: JsonRequest,
  schema: S,
): Promise<z.infer<S>> {
  return schema.parse(await c.req.json());
}
