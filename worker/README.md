# VisionLab Worker

The [entry point](src/index.ts) registers Hono routes and a daily IndexNow task. D1 stores records and R2 handles media. The IndexNow verification value matches a text file served by the website.

## Local setup

From this directory, run the following commands in a fresh clone. The second command creates a local signing secret once and refuses to overwrite an existing file.

```sh
npm ci
node -e "require('fs').writeFileSync('.dev.vars', 'JWT_SECRET='+require('crypto').randomBytes(32).toString('hex'), {flag:'wx',mode:0o600})"
npm run db:migrate:local
npm run typecheck
npm test
npm run dev
```

Check http://127.0.0.1:8787/api/health. The local schema has no seed data. Direct uploads require separate test storage and credentials.

## Operations

Production uses its own Wrangler config. Keep JWT and R2 credentials in Worker secrets and local overrides in ignored files. The deployment and remote migration scripts affect live resources. For a local packaging check, use `npx wrangler deploy --dry-run`.

## Migrations

`schema.sql` is the baseline for a fresh database. Changes for existing databases live in `migrations/` and are applied manually:

```sh
npx wrangler d1 execute visionlab-d1 --remote --file=migrations/2026-12-22_account_role.sql
```

The project does not use `wrangler d1 migrations apply` yet: a fresh database already has the new columns from `schema.sql`, so replaying the migration files would fail. Baseline the production database before switching to that workflow.

## Accounts

Existing accounts were migrated as `Admin`. Accounts created through `/api/account/register` default to `Editor` unless an admin passes `"role": "Admin"`. Every authenticated account can manage content; only admins can create accounts.

Login is limited to 10 failed attempts per email in a 15 minute window. Passwords use PBKDF2-SHA256, and legacy salted SHA-256 hashes are upgraded on the next successful login.
