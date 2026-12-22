# VisionLab · ASP.NET Core API (earlier implementation)

This folder keeps the original ASP.NET Core and MySQL service next to the Worker that replaced it in production. It is a reference for the data model and authentication setup, not the live service.

## Layout

| Path | Contents |
| --- | --- |
| `API/` | Controllers, exception middleware, JWT authentication and startup |
| `BusinessObject/` | DTOs, domain services, password hashing and storage helpers |
| `DataAccess/` | EF Core entities, repositories and the MySQL context |
| `tests/` | xUnit tests for slugs and password hashing |

## Run

```sh
dotnet test labapi.sln -c Release
```

The .NET 10 SDK builds the solution. Running the API needs a MySQL database and local credentials; the Dockerfile, `docker-compose.yml` and `.env.example` describe the earlier deployment.

The live API is the Hono Worker in [`../worker`](../worker).
