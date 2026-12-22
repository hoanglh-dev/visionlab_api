-- Applied to existing databases on 2026-12-22.
-- New databases get these columns from schema.sql instead.
ALTER TABLE Account ADD COLUMN Role TEXT;
UPDATE Account SET Role = 'Admin' WHERE Role IS NULL;
