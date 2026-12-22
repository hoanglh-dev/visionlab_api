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

Database changes are versioned in `migrations/` and tracked by Wrangler in the `d1_migrations` table:

```sh
npm run db:migrate:local
npm run db:migrate:remote
```

`0001_baseline.sql` is the original schema and later files alter it. `schema.sql` is a snapshot of the current schema for reference. The local and production migration tables are already baselined, so both commands are safe to run.

## Accounts

Existing accounts were migrated as `Admin`. Accounts created through `/api/account/register` default to `Editor` unless an admin passes `"role": "Admin"`. Every authenticated account can manage content; only admins can create accounts.

Login is limited to 10 failed attempts per email in a 15 minute window. Passwords use bcrypt, and the session is an HttpOnly cookie with a revocable token version.

Comment and reaction mutations require an authenticated editor, and editors may moderate any entry; the anonymous `Token` field is kept for display, not authorization.
