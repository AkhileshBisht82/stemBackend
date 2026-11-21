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
- **Admin** – Provision an administrator from secret configuration; list/view users, change roles, and soft-delete accounts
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

### Teacher registration

Teachers can register through `POST /api/Auth/register` using their own email address and `"role": "Teacher"`. No teacher registration code is required. The account is associated with that unique email address, and the teacher must verify it using the emailed OTP (or the Development log code) before signing in. Student and parent accounts follow the same email-verification flow. Teacher email verification does not automatically connect the teacher to a school, classroom, or students.

Student registration accepts either `"role": "Kid"` or `"role": "student"` (numeric `0` is also supported) and requires `schoolName` and `schoolAddress`, which are saved on the student profile. For example:

```json
{
  "fullName": "Student Name",
  "email": "student@example.com",
  "password": "StudentPass123!",
  "role": "Kid",
  "schoolName": "Example School",
  "schoolAddress": "10 Main Street, Example City"
}
```

Admins can retrieve student records for a school with `GET /api/admin/users/students/by-school?schoolName=Example%20School`. The response includes each student's school name and address; this endpoint requires an Admin JWT.

### Provision an administrator

Public registration cannot create administrators. Configure `Admin__Email` and `Admin__Password` (at least 12 characters) as environment variables or deployment secrets; optionally set `Admin__FullName`. On startup, the API creates that verified Admin account if the email is unused. It does not reset an existing account's password or elevate an existing non-admin account. For local PowerShell testing, set these variables in the same terminal before running the API; do not put real credentials in appsettings or source control. After provisioning, sign in through `POST /api/Auth/login` and use the JWT with Swagger's **Authorize** button.

Admin-only endpoints require the Admin role: `GET /api/admin/users`, `GET /api/admin/users/students/by-school?schoolName=Example%20School`, `GET /api/admin/users/{userId}`, `PUT /api/admin/users/{userId}/role` with a numeric role (`0` = Kid, `1` = Parent, `2` = Teacher, `3` = Admin), and `DELETE /api/admin/users/{userId}`. Deletion is a reversible soft-delete. Administrators cannot delete themselves, remove their own Admin role, or remove/demote the last active administrator. Account status and role are checked on each request, so deletion or role changes immediately invalidate existing tokens.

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

- New passwords use salted PBKDF2-SHA256; existing legacy SHA-256 hashes are upgraded on successful login.
- Development startup idempotently seeds the catalog and sample dashboard accounts/activity; fixed demo credentials must never be used in production.
- Configure `Jwt__Key` as a secret of at least 32 bytes outside Development; never reuse the development-only key in production.
