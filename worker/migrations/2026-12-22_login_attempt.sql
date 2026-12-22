-- Applied to existing databases on 2026-12-22.
-- New databases get this table from schema.sql instead.
CREATE TABLE IF NOT EXISTS LoginAttempt (
  "Key" TEXT PRIMARY KEY NOT NULL,
  "Count" INTEGER NOT NULL DEFAULT 0,
  "WindowStart" INTEGER NOT NULL
);
