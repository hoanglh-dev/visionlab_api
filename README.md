# VisionLab · Research publishing API

[![CI](https://github.com/hoanglh-dev/visionlab_api/actions/workflows/ci.yml/badge.svg)](https://github.com/hoanglh-dev/visionlab_api/actions/workflows/ci.yml)

[Live website](https://visionlab.ai.vn/) · [Web client](https://github.com/hoanglh-dev/visionlab_client)

The lab manages publications, authors and news in one catalog. It is CVAR Lab, the Computer Vision and AI Research Group at FPT University Can Tho. The current API runs on Cloudflare Workers with Hono, D1 and R2. The original ASP.NET Core and MySQL implementation remains in this repository to show how the data model and routes evolved.

Started in 2025 as the lab's ASP.NET Core API, it now runs on Cloudflare Workers. The public history was consolidated for release, so the commit list is shorter than the development timeline.

## Explore the migration

| Area | ASP.NET Core | Worker |
| --- | --- | --- |
| Publication records | [Controller](API/Controller/PublicationController.cs) | [Queries and routes](worker/src/routes/publication.ts) |
| News editing | [Controller](API/Controller/NewsController.cs) | [Publication date handling](worker/src/routes/news.ts) |
| Data model | [MySQL schema](database_schema.sql) | [D1 schema](worker/schema.sql) |

## Architecture

```mermaid
flowchart LR
  client[Next.js client] --> worker[Hono Worker]
  worker --> d1[(D1)]
  worker --> r2[(R2 media)]
  legacy[ASP.NET Core API<br/>earlier implementation] --> mysql[(MySQL)]
  legacy -.-> r2
```

The Worker is the live service. The ASP.NET Core path is kept as a reference for the original data model and authentication setup.

## .NET project layout

| Project | Responsibility |
| --- | --- |
| `API/` | Controllers, JWT authentication and startup |
| `BusinessObject/` | Domain services and password hashing |
| `DataAccess/` | EF Core repositories, entity models and the MySQL context |

## API surface

| Route group | Purpose |
| --- | --- |
| `/api/health` | Deployment health |
| `/api/member`, `/api/account` | People and editor accounts |
| `/api/publication`, `/api/publicationtype` | Research catalog and filters |
| `/api/news`, `/api/newscategory` | Lab news |
| `/api/product` | Applications and products |
| `/api/comment`, `/api/reply`, `/api/reaction`, `/api/commentreaction` | Reader interactions |
| `/api/imageupload` | Presigned R2 uploads (authenticated) |
| `/api/search` | Cross-record search |

Read endpoints are public. Create, update and delete endpoints require a bearer JWT.

When an editor omits a publication date, the API keeps the existing date on update and supplies the current time on creation. The [local regression check](worker/scripts/test_news_create.mjs) exercises both paths.

## Run locally

Follow the [Worker setup](worker/README.md) for the current service. The database starts empty. No lab records, editor accounts or storage credentials are included.

To build the earlier implementation and its tests, run `dotnet test labapi.sln -c Release` from the repository root with the .NET 10 SDK. It needs a separate MySQL database and local credentials to run.
