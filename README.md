# .NET Starter

Minimal .NET 10 API using ASP.NET Core Minimal APIs, Entity Framework Core and PostgreSQL 18.

## Getting started

Store the development connection string outside the repository:

```bash
dotnet user-secrets set \
  "ConnectionStrings:Starter" \
  "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=postgres" \
  --project Starter.Api
```

Start PostgreSQL, restore packages and run the API:

```bash
docker compose up -d
dotnet restore
dotnet ef database update \
  --project Starter.Infrastructure \
  --startup-project Starter.Api
dotnet run --project Starter.Api
```

The credentials in `compose.yml` are intended for local development only. Use a secret manager in production.

Health probes are available at:

- `/health/live` — the API process is running.
- `/health/ready` — the API can connect to PostgreSQL.

## Tests

`Starter.UnitTests` has no external dependencies. `Starter.IntegrationTests` starts a disposable PostgreSQL 18 container and requires Docker.

```bash
dotnet test
```
