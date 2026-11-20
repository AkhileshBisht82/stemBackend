# STEM App Backend (Makerzoid-style)

Clean Architecture ASP.NET Core 10 Web API for a STEM robot building + coding educational platform.

## Solution Structure

```
STEMApp.Backend/
├── STEMApp.API/                 → Controllers + Program.cs + Swagger
├── STEMApp.Application/         → DTOs, Service Interfaces, Business Services
├── STEMApp.Core/                → Entities, Enums, Repository Interfaces
└── STEMApp.Infrastructure/      → EF Core SQL Server DbContext, repositories, DI, seed data
```

## Layers

| Layer | Responsibility |
|-------|----------------|
| **API** | Controllers, JWT Auth, Swagger, CORS |
| **Application** | Business logic (Services), DTOs, Interfaces |
| **Core** | Domain Entities, Enums, Repository contracts |
| **Infrastructure** | EF Core SQL Server data access, DI registration, development seed data |

## Features Included

- **Auth** – Email registration, single-use OTP verification, Login / JWT / Get current user
- **Kits** – List kits, activate kit with code, my kits
- **Models** – Building models by kit, step-by-step instructions, featured
- **Courses** – Courses + lessons, redeem course code
- **Projects** – Create / update / delete / public gallery / remix Scratch projects
- **Progress** – Track build/course progress + user stats

## How to Run

### Prerequisites
- .NET 10 SDK
- SQL Server LocalDB for the default development connection string

### Commands

From the repository root:

```powershell
dotnet restore STEMApp.Backend\STEMApp.Backend\STEMApp.sln
dotnet run --project STEMApp.Backend\STEMApp.Backend\STEMApp.API\STEMApp.API.csproj
```

Swagger UI will be available at:
```
https://localhost:<port>/swagger
```

### Development dashboard accounts

Development startup seeds sample student, parent, and teacher accounts along with a classroom, enrollment, kit, progress, project, and badge. Sign in through `POST /api/Auth/login` with any of these accounts; all use the demo password `Demo123!`:

| Role | Email |
|---|---|
| Student | `demo.student@example.com` |
| Student | `demo.student2@example.com` |
| Parent | `demo.parent@example.com` |
| Teacher | `demo.teacher@example.com` |

Use the returned JWT with **Authorize** in Swagger, then try `GET /api/dashboards/student`, `/parent`, or `/teacher` with the matching role. These fixed demo credentials are for local Development only; never use them in production.

### Test Flow in Swagger

1. `POST /api/auth/register` → create an unverified user; the API returns `202 Accepted` without a token.
2. `POST /api/auth/verify-email` with the email and six-digit code → verify the account and receive a JWT.

3. Click **Authorize** in Swagger → paste `Bearer <token>`
4. Try protected endpoints (activate kit, create project, update progress…)

In Development, read the verification code in the API log output. Outside Development, configure SMTP so the code is emailed. `POST /api/auth/resend-verification` requests another code. Codes expire after 10 minutes, allow five attempts, and resends are throttled for 60 seconds.

For non-Development environments, configure `Email__Smtp__Host`, `Email__Smtp__FromAddress`, and optionally `Email__Smtp__FromName`, `Email__Smtp__Port` (default `587`), `Email__Smtp__UseSsl` (default `false`, STARTTLS), `Email__Smtp__UserName`, and `Email__Smtp__Password`. Set SMTP username and password together; keep credentials in environment variables or a secret store, never in appsettings or source control. The Development sender logs codes only to local application logs.

### Demo Activation Codes
- Kit codes start with: `RMP`, `SB`, `SRJ`
- Course codes: `MECH01`, `PROG03`

## Database configuration

The API uses `STEMAppDbContext` and EF Core SQL Server. The default connection string is in `STEMApp.API\appsettings.json` and targets LocalDB database `STEMAppDb`. Startup applies pending migrations; Development also seeds sample data when the database has no kits. Data persists across API restarts.

To use another SQL Server, override `ConnectionStrings:STEMApp` with the `ConnectionStrings__STEMApp` environment variable; do not commit credentials.

### Migrations

The repository pins `dotnet-ef` in `dotnet-tools.json`. From the repository root:

```powershell
dotnet tool restore
dotnet ef database update --project STEMApp.Backend\STEMApp.Backend\STEMApp.Infrastructure\STEMApp.Infrastructure.csproj --startup-project STEMApp.Backend\STEMApp.Backend\STEMApp.API\STEMApp.API.csproj
```

To add a migration after changing the entities or `STEMAppDbContext`:

```powershell
dotnet ef migrations add MigrationName --project STEMApp.Backend\STEMApp.Backend\STEMApp.Infrastructure\STEMApp.Infrastructure.csproj --startup-project STEMApp.Backend\STEMApp.Backend\STEMApp.API\STEMApp.API.csproj --output-dir Data\Migrations
```

The existing LocalDB created before migrations was preserved and baselined as `InitialCreate`; no tables or data were dropped. For another database created with `EnsureCreated`, verify its schema matches the initial migration before recording that migration as applied. Production schema updates should use reviewed migration scripts or `dotnet ef database update`.

## Notes

- Password hashing is simple SHA256 (replace with ASP.NET Identity / BCrypt in production).
- Development startup idempotently seeds the catalog and sample dashboard accounts/activity; fixed demo credentials must never be used in production.
- Configure `Jwt__Key` as a secret of at least 32 bytes outside Development; never reuse the development-only key in production.
