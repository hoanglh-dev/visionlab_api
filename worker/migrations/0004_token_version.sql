-- Applied to existing databases on 2026-12-22.
-- New databases get this column from schema.sql instead.
ALTER TABLE Account ADD COLUMN TokenVersion INTEGER NOT NULL DEFAULT 0;
