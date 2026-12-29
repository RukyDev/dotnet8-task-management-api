# Task Management API (.NET 8)

A layered ASP.NET Core Web API for managing tasks (todos) and categories, with search, priority and due-date handling, external API integration and automated tests.

## What it does

- Create, read, update and delete todos and categories
- Search and filter tasks, including priority and due date
- Import sample todos from an external API at startup
- Weather lookup through an external weather API
- Swagger/OpenAPI documentation in Development

## Architecture

- `SeamLessTodoAPI/Controllers`: HTTP endpoints (`TodoController`, `CategoryController`)
- `SeamLessTodoAPI/Services`: business logic and external API clients
- `SeamLessTodoAPI/DTOs`: request/response contracts, separate from persistence models
- `SeamLessTodoAPI/Model`: EF Core entities and DbContext
- `SeamLessTodoAPI/Migrations`: EF Core database migrations
- `SeamLessTodoAPI.Test`: xUnit tests using Moq, FluentAssertions and EF Core InMemory

The API uses the repository/service pattern so controllers stay thin and services can be unit tested without a database.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- SQL Server (local instance, Docker container, or Azure SQL)
- Internet access on first run: a startup task imports sample data from an external API
- Optional: EF Core CLI tools, `dotnet tool install --global dotnet-ef`

## Configuration

No secrets are committed to this repository. Supply configuration through .NET user-secrets (local development) or environment variables (deployment). See `SeamLessTodoAPI/appsettings.example.json` for the shape.

| Key | Required | Purpose |
|-----|----------|---------|
| `ConnectionStrings:DefaultConnection` | Yes | SQL Server connection string |
| `ExternalApis:WeatherApi:ApiKey` | Yes for weather endpoint | Weather API key |
| `ExternalApis:TodoApiUrl` | Yes | Base URL of the external todo import API |

Local setup with user-secrets:

```bash
cd SeamLessTodoAPI
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=TodoDb;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "ExternalApis:WeatherApi:ApiKey" "<your-weather-api-key>"
dotnet user-secrets set "ExternalApis:TodoApiUrl" "https://dummyjson.com"
```

Environment variable equivalents use double underscores, for example `ConnectionStrings__DefaultConnection`.

## Run it

From the repository root:

```bash
dotnet restore
dotnet ef database update --project SeamLessTodoAPI
dotnet run --project SeamLessTodoAPI
```

Then open the Swagger UI at the URL printed in the console (Development environment) to explore and call the endpoints.

## Test it

```bash
dotnet test SeamLessTodoAPI.Test
```

Tests cover the todo service, repository behaviour and external service integration points, using an in-memory database where persistence is needed.

## Notes and limitations

- The startup seeding task runs on application start and calls the external todo API, so the first run needs network access and a reachable database.
- This is a focused API sample, not a full product: there is no user authentication or multi-tenancy.
- Never commit real connection strings or API keys. If a credential was ever committed, rotate it; deleting the file does not remove it from Git history.
