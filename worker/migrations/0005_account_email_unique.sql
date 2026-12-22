-- Applied to existing databases on 2026-12-22.
-- New databases get this index from schema.sql instead.
UPDATE Account SET email = lower(trim(email)) WHERE email IS NOT NULL;
CREATE UNIQUE INDEX IF NOT EXISTS "idx_account_email" ON "Account" (lower("email"));
