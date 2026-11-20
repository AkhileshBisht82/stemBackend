# STEM Platform backend

This is the first vertical slice from `STEM_Backend_Architecture.md`:

- layered projects: API, Application, Domain, Contracts;
- project catalogue with a seeded Robot Car project;
- tenant-aware classroom enrolment, assignments, assemblies, server validation, submission, dashboard aggregation, and optimistic concurrency;
- consistent `400`, `401`, `404`, `409`, and `422` JSON errors.

## Run

```powershell
dotnet run --project src/STEM.API
```

`GET /health` and `GET /api/v1/projects` are available immediately.

## Authentication and persistence boundary

Protected endpoints intentionally fail closed with `401` until `ICurrentUser` is implemented using validated ASP.NET Core Identity/OIDC claims. Request headers are **not** accepted as identity.

`InMemoryPlatformStore` exists solely to make the use-case code executable without infrastructure packages. Replace it with an EF Core SQL Server implementation of `IPlatformStore` (or purpose-specific repositories) before retaining data or deploying. The repository-local `NuGet.Config` avoids the inaccessible user-level NuGet configuration; add approved package sources when installing EF Core and your identity provider.

## Seed IDs

The Robot Car project ID is `66666666-6666-6666-6666-666666666666`. Seed identity IDs are kept in `SeedData.cs` for development tests only.
