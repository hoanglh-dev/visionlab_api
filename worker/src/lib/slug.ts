export function generateSlug(input?: string | null): string {
  if (!input || !input.trim()) return "item";

  let value = input
    .normalize("NFD")
    .replace(/\p{M}/gu, "")
    .replace(/đ/g, "d")
    .replace(/Đ/g, "D")
    .toLowerCase()
    .replace(/[^a-z0-9]+/g, "-")
    .replace(/-{2,}/g, "-")
    .replace(/^-+|-+$/g, "");

  const maxLength = 100;
  if (value.length > maxLength) {
    const cut = value.slice(0, maxLength);
    const lastDash = cut.lastIndexOf("-");
    value = (lastDash > 40 ? cut.slice(0, lastDash) : cut).replace(/-+$/, "");
  }

  return value || "item";
}

export function isUuid(value: string): boolean {
  return /^[0-9a-f]{8}-[0-9a-f]{4}-[1-8][0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/i.test(
    value,
  );
}
