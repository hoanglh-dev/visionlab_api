# VisionLab Worker

The [entry point](src/index.ts) registers Hono routes and a daily IndexNow task. D1 stores records and R2 handles media. The IndexNow verification value matches a text file served by the website.

## Local setup

From this directory, run the following commands in a fresh clone. The second command creates a local signing secret once and refuses to overwrite an existing file.

```sh
npm ci
node -e "require('fs').writeFileSync('.dev.vars', 'JWT_SECRET='+require('crypto').randomBytes(32).toString('hex'), {flag:'wx',mode:0o600})"
npm run db:migrate:local
npm run typecheck
npm run dev
```

Check http://127.0.0.1:8787/api/health. The local schema has no seed data. Direct uploads require separate test storage and credentials.

## Operations

Production and staging have separate Wrangler configs. Keep JWT and R2 credentials in Worker secrets and local overrides in ignored files. The deployment and remote migration scripts affect live resources. For a local packaging check, use `npx wrangler deploy --dry-run`.
