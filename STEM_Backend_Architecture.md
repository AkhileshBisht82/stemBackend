# STEM Learning Platform — Backend Architecture

## 1. Project Overview

Build a school-focused STEM learning platform supporting both virtual 3D learning and physical robotics kits. The first major product priority is the 3D Builder.

The platform supports:
- Students: courses, projects, 3D assembly, Blockly coding, simulation, achievements.
- Teachers: classrooms, assignments, project review, progress reports.
- School administrators: users, classrooms, kits, school settings.
- Platform administrators: curriculum, assets, tenant administration.

## 2. Recommended Backend Stack

- ASP.NET Core Web API
- C# / .NET
- Entity Framework Core
- SQL Server / Azure SQL
- ASP.NET Core Identity (or an external OIDC identity provider)
- SignalR for real-time features
- Azure Blob Storage for GLB models, textures, images, and videos
- Redis (optional initially) for caching
- Azure App Service or container hosting
- Azure Monitor / Application Insights for observability

Start with a **modular monolith**. Keep modules separated in code, but deploy together. Avoid microservices until scale or team ownership justifies them.

## 3. High-Level Architecture

```text
Web / Mobile Clients
  ├── Student React/PWA
  ├── Teacher React Portal
  ├── School Admin Portal
  └── Later: Flutter Mobile App
          |
          v
ASP.NET Core Web API
  ├── Identity & Access
  ├── School & Classroom
  ├── Curriculum & Learning
  ├── Project Catalog
  ├── 3D Assets
  ├── Assembly & Validation
  ├── Blockly Programs
  ├── Simulation
  ├── Devices & Hardware
  ├── Progress & Assessment
  └── Achievements
          |
          v
Infrastructure
  ├── SQL Server / Azure SQL
  ├── Azure Blob Storage
  ├── Redis (optional)
  ├── SignalR
  └── Monitoring / Logging
```

**3D runtime responsibility:** The browser handles rendering, camera, selection, transforms, connector snapping, and responsive interaction. The backend stores project definitions, asset metadata, saved assemblies, versions, assignment information, and learning records. Do not send every drag or rotation event to the API.

## 4. Solution / Repository Structure

Suggested solution:

```text
STEM.Platform/
├── STEM.Platform.sln
├── src/
│   ├── STEM.API/
│   │   ├── Controllers/
│   │   ├── Middleware/
│   │   ├── Filters/
│   │   ├── Extensions/
││   │   └── Program.cs
│   ├── STEM.Application/
│   │   ├── Common/
│   │   ├── Identity/
│   │   ├── Schools/
│   │   ├── Classrooms/
││   │   ├── Students/
││   │   ├── Courses/
││   │   ├── Lessons/
││   │   ├── Projects/
││   │   ├── Assets/
││   │   ├── Assemblies/
││   │   ├── Programs/
││   │   ├── Devices/
││   │   ├── Progress/
││   │   └── Assessments/
││   ├── STEM.Domain/
││   │   ├── Common/
││   │   ├── Schools/
││   │   ├── Learning/
││   │   ├── Projects/
││   │   ├── Builder/
││   │   ├── Robotics/
││   │   └── Progress/
││   ├── STEM.Infrastructure/
││   │   ├── Persistence/
││   │   ├── Configurations/
││   │   ├── Repositories/
││   │   ├── Storage/
││   │   ├── Identity/
││   │   ├── Messaging/
│││   │   └── Monitoring/
││   └── STEM.Contracts/
││       ├── Requests/
││       ├── Responses/
││       └── Events/
└── tests/
    ├── STEM.Domain.Tests/
    ├── STEM.Application.Tests/
    └── STEM.API.IntegrationTests/
```

Layer responsibilities:

- **API:** HTTP endpoints, authentication, request validation, response codes, middleware.
- **Application:** use cases, orchestration, DTOs, validation, interfaces.
- **Domain:** entities, value objects, business rules, domain services.
- **Infrastructure:** EF Core, SQL, Blob Storage, identity implementation, external services.
- **Contracts:** API DTOs and integration contracts (keep domain entities out of API responses).

## 5. Backend Modules

### 5.1 Identity and Access

Responsibilities:
- Sign in and sign out.
- Account provisioning and invitations.
- Role and permission management.
- School-scoped access.
- Password reset and account recovery.
- Session and refresh-token policies.

Roles (initial):
- PlatformAdmin
- SchoolAdmin
- Teacher
- Student
- Parent/Guardian (optional MVP)

Use policy-based authorization rather than relying only on role names. Enforce school/tenant scope on every school-owned resource. Students should not be able to access other students' records.

### 5.2 School and Classroom

Responsibilities:
- Create and update schools.
- Create classrooms and grade groups.
- Enroll students.
- Assign teachers to classrooms.
- Manage school settings and kit inventory (later).

### 5.3 Curriculum and Learning

Entities:
- Course
- Module
- Lesson
- LearningObjective
- Resource
- Assessment

Responsibilities:
- Organize learning paths.
- Publish and version lessons.
- Track completion.
- Deliver lesson resources.

### 5.4 Project Catalog

STEM projects are reusable content templates, such as Robot Car or Obstacle Avoider.

Project metadata:
- Title, description, age/grade range.
- Subject and skills.
- Difficulty.
- Estimated duration.
- Required parts and kits.
- Project version.
- Published state.
- Instruction sequence.

### 5.5 3D Asset Catalog

Responsibilities:
- Store part metadata.
- Provide asset manifests.
- Store GLB/texture files in Blob Storage.
- Maintain asset versions and compatibility.
- Provide signed URLs or controlled asset access.

SQL stores metadata; Blob Storage stores binary model files.

### 5.6 Assembly Service

Responsibilities:
- Create student assemblies from project templates.
- Save and load assembly snapshots.
- Validate part presence and connections.
- Track instruction-step progress.
- Save assembly versions.
- Submit assemblies for teacher review.

The backend validates educational completion rules. The browser remains responsible for low-latency drag, transform, and snap previews.

### 5.7 Coding and Program Service

Responsibilities:
- Store Blockly workspace JSON.
- Associate programs with projects and students.
- Validate program structure.
- Compile into a platform-neutral command format.
- Track program versions and test results.

Do not execute arbitrary student-generated JavaScript on the backend. Use a constrained command representation and a sandboxed client/device execution layer.

### 5.8 Simulation Service

Initial simulations can run client-side. Backend responsibilities may include:
- Simulation configurations.
- Scenario definitions.
- Saving simulation results.
- Assessment results.
- Shared simulation sessions (later).

### 5.9 Device and Robotics Service

Responsibilities:
- Device registration and ownership.
- Device/firmware metadata.
- Kit-to-device mapping.
- Pairing metadata and access authorization.
- Command profile definitions.
- Device activity and diagnostic records.

Motor/sensor commands should usually be sent from the paired client to the device over BLE, Wi-Fi, or USB. Avoid routing real-time motor control through cloud APIs. Include safety limits, command validation, emergency-stop behavior, and disconnect handling.

### 5.10 Progress and Assessment

Track:
- Lesson completion.
- Project step completion.
- Assembly validation.
- Program attempts and test outcomes.
- Hint usage.
- Assignment submissions.
- Teacher rubric scores.
- XP and achievements.

Avoid collecting unnecessary child data. Define school/guardian permissions, retention, and deletion policies.

## 6. Core Database Design

Use SQL Server. All school-owned records should include a tenant/school identifier or have an explicit tenant relationship.

### School and identity

- Schools(Id, Name, Status, CreatedAt)
- Users(Id, SchoolId, DisplayName, Email, Status)
- UserRoles(UserId, RoleId)
- Classrooms(Id, SchoolId, Name, Grade, AcademicYear)
- ClassroomStudents(ClassroomId, StudentId, JoinedAt)
- ClassroomTeachers(ClassroomId, TeacherId)

### Curriculum

- Courses(Id, Title, Description, GradeMin, GradeMax, Status, Version)
- Modules(Id, CourseId, Title, SortOrder)
- Lessons(Id, ModuleId, Title, ContentJson, SortOrder)
- LessonResources(Id, LessonId, ResourceType, StorageKey, MetadataJson)

### Projects and assets

- Projects(Id, Title, Description, Difficulty, GradeMin, GradeMax, EstimatedMinutes, Version, Status)
- ProjectParts(ProjectId, PartId, Quantity)
- ProjectSteps(Id, ProjectId, StepNumber, Title, InstructionJson, ValidationJson)
- Parts(Id, Name, Category, AssetKey, Version, MetadataJson, Status)
- PartConnectors(Id, PartId, ConnectorName, ConnectorType, PositionJson, RotationJson, CompatibilityJson)

### Student assemblies

- StudentAssemblies(Id, SchoolId, StudentId, ProjectId, AssignmentId, Status, Version, CreatedAt, UpdatedAt)
- AssemblyParts(Id, AssemblyId, PartId, InstanceId, TransformJson, PropertiesJson)
- AssemblyConnections(Id, AssemblyId, PartInstanceA, ConnectorA, PartInstanceB, ConnectorB, ConnectionType)
- AssemblyVersions(Id, AssemblyId, Version, SnapshotJson, CreatedAt, CreatedBy)

### Coding and devices

- BlocklyPrograms(Id, SchoolId, StudentId, ProjectId, Name, WorkspaceJson, Version, CreatedAt, UpdatedAt)
- ProgramRuns(Id, ProgramId, RunType, Status, ResultJson, StartedAt, CompletedAt)
- Devices(Id, SchoolId, DeviceType, FirmwareVersion, Status, MetadataJson)
- StudentDevices(StudentId, DeviceId, AssignedAt)

### Assignments and progress

- Assignments(Id, SchoolId, ClassroomId, TeacherId, ProjectId, Title, DueAt, RubricJson, Status)
- AssignmentSubmissions(Id, AssignmentId, StudentId, AssemblyId, ProgramId, SubmittedAt, Status)
- StudentProgress(Id, SchoolId, StudentId, CourseId, LessonId, ProjectId, ProgressPercent, Status, UpdatedAt)
- AssessmentResults(Id, StudentId, AssignmentId, Score, FeedbackJson, CreatedAt)
- Achievements(Id, Code, Title, Description, CriteriaJson)
- StudentAchievements(StudentId, AchievementId, EarnedAt)

Use appropriate foreign keys, indexes, unique constraints, and soft-delete only where justified. Keep frequently queried fields relational; use JSON for flexible snapshots and model-specific metadata.

## 7. 3D Assembly Data Format

Example assembly snapshot:

```json
{
  "schemaVersion": 1,
  "assemblyId": "assembly-1001",
  "projectId": "robot-car-001",
  "parts": [
    {
      "instanceId": "instance-chassis",
      "partId": "chassis-001",
      "position": [0, 0, 0],
      "rotation": [0, 0, 0],
      "scale": [1, 1, 1]
    },
    {
      "instanceId": "instance-wheel-left",
      "partId": "wheel-001",
      "position": [0.2, 0, 0],
      "rotation": [0, 0, 0],
      "scale": [1, 1, 1]
    }
  ],
  "connections": [
    {
      "partInstanceA": "instance-chassis",
      "connectorA": "left-axle",
      "partInstanceB": "instance-wheel-left",
      "connectorB": "wheel-axle",
      "type": "axle"
    }
  ]
}
```

Store rotations consistently. Prefer quaternions in persisted transform data if arbitrary 3D rotations are expected; Euler angles may be used for display or simpler interfaces. Define coordinate system and units globally.

## 8. API Design

Base prefix: `/api/v1`

### Identity
- POST `/auth/login`
- POST `/auth/logout`
- POST `/auth/refresh`
- GET `/auth/me`

### Schools and classrooms
- GET `/schools/{schoolId}`
- POST `/classrooms`
- GET `/classrooms/{classroomId}`
- POST `/classrooms/{classroomId}/students`
- POST `/classrooms/{classroomId}/teachers`

### Curriculum
- GET `/courses`
- GET `/courses/{courseId}`
- GET `/lessons/{lessonId}`

### Project catalog and assets
- GET `/projects`
- GET `/projects/{projectId}`
- GET `/projects/{projectId}/builder-config`
- GET `/parts`
- GET `/parts/{partId}`
- GET `/assets/{assetId}/manifest`

### Assemblies
- POST `/assemblies`
- GET `/assemblies/{assemblyId}`
- PUT `/assemblies/{assemblyId}`
- POST `/assemblies/{assemblyId}/validate`
- POST `/assemblies/{assemblyId}/steps/{stepId}/complete`
- POST `/assemblies/{assemblyId}/submit`

### Coding
- POST `/programs`
- GET `/programs/{programId}`
- PUT `/programs/{programId}`
- POST `/programs/{programId}/compile`
- POST `/programs/{programId}/runs`

### Devices
- POST `/devices/register`
- GET `/devices`
- GET `/devices/{deviceId}`
- POST `/devices/{deviceId}/pairing/authorize`

### Assignments and progress
- POST `/assignments`
- GET `/assignments`
- GET `/assignments/{assignmentId}`
- POST `/assignments/{assignmentId}/submit`
- GET `/students/me/dashboard`
- GET `/students/me/progress`

Use DTOs, pagination, consistent error responses, validation, and versioning. Use optimistic concurrency for saved assemblies so simultaneous edits do not silently overwrite each other.

## 9. Example Dashboard API Response

`GET /api/v1/students/me/dashboard`

```json
{
  "student": {
    "displayName": "Alex",
    "grade": 6
  },
  "statistics": {
    "xp": 850,
    "streakDays": 7,
    "completedProjects": 12,
    "badges": 4
  },
  "currentProject": {
    "projectId": "robot-car-001",
    "title": "Build a Robot Car",
    "progressPercent": 65,
    "currentStep": 8,
    "totalSteps": 12
  },
  "assignments": [],
  "recommendedProjects": [],
  "weeklyActivity": []
}
```

The dashboard endpoint should aggregate data efficiently. Avoid frontend waterfalls of many API calls for the initial dashboard view.

## 10. Application Security

- HTTPS everywhere.
- Identity with secure password handling or managed OIDC.
- Policy-based authorization.
- School/tenant isolation on every request.
- Validate school membership and resource ownership.
- Rate-limit authentication and sensitive endpoints.
- Use secure, short-lived asset access tokens/URLs where needed.
- Validate uploaded files and limit file size/type.
- Never trust client-provided assembly completion or score.
- Audit administrative changes.
- Protect student data and minimize collection.
- Define consent, retention, export, and deletion procedures appropriate to school and child users.
- Avoid public student profiles and unrestricted student messaging in the initial product.

## 11. Storage and Asset Delivery

### SQL Server
Store:
- Users and school structure.
- Curriculum and project definitions.
- Asset metadata.
- Assembly records and snapshots.
- Programs and progress.
- Assignments and assessments.

### Azure Blob Storage
Store:
- GLB models.
- Textures.
- Images.
- Videos.
- Lesson documents.
- Optional submission screenshots.

Recommended asset workflow:
1. Admin uploads an asset.
2. Backend validates and records metadata.
3. Asset is processed/optimized by an asset pipeline.
4. Versioned file is stored in Blob Storage.
5. Manifest is published.
6. Client downloads only the assets required by the current project.

## 12. Real-Time Features

Use SignalR for:
- Classroom activity updates.
- Assignment status.
- Teacher monitoring of project completion.
- Collaborative building (future).
- Simulation/session status.

Do not use SignalR as a substitute for ordinary CRUD APIs. Use REST for project loading and saving, and real-time events for live updates.

## 13. Testing Strategy

### Domain tests
- Connector compatibility.
- Assembly rules.
- Project completion criteria.
- Progress calculations.
- Achievement criteria.

### Application tests
- Use-case orchestration.
- Authorization rules.
- Assignment submission.
- Assembly validation.

### API integration tests
- Authentication.
- Tenant isolation.
- CRUD endpoints.
- Validation and error handling.
- Concurrent assembly updates.

### Frontend tests
- Builder interactions.
- Snap behavior.
- Undo/redo.
- Asset loading failures.
- Responsive behavior.

### Hardware tests
- Pairing.
- Commands.
- Sensor data.
- Disconnect handling.
- Emergency stop.

## 14. Deployment Architecture

Initial deployment:
- React static application hosted on Azure Static Web Apps or App Service.
- ASP.NET Core API on Azure App Service.
- Azure SQL Database.
- Blob Storage for 3D assets and media.
- Application Insights/Azure Monitor.
- Redis only when caching needs are demonstrated.

Environments:
- Development
- Staging
- Production

Use CI/CD to run tests, build the API and web application, apply reviewed database migrations, and deploy to staging before production. Store secrets in managed secret storage; do not commit them to source control.

## 15. Implementation Roadmap

### Milestone 1 — Backend foundation
- Create solution and projects.
- Configure dependency injection.
- Add EF Core and SQL Server.
- Add authentication.
- Create school, classroom, student, and teacher models.
- Implement tenant-aware authorization.

### Milestone 2 — Project and asset catalog
- Create project and part entities.
- Add connector metadata.
- Implement asset upload and Blob Storage integration.
- Publish versioned project manifests.

### Milestone 3 — Assembly backend
- Create assembly save/load endpoints.
- Store part transforms and connection data.
- Implement assembly versions and optimistic concurrency.
- Implement server-side completion validation.
- Track instruction progress.

### Milestone 4 — Learning and teacher workflow
- Courses, lessons, assignments.
- Classroom enrollment.
- Student submissions.
- Teacher review and feedback.
- Progress dashboards.

### Milestone 5 — Blockly and robotics
- Save Blockly workspace.
- Compile to common robot commands.
- Add simulator adapter.
- Add device profiles.
- Implement client-side hardware connection and safety controls.

### Milestone 6 — School pilot
- Onboard one or two schools.
- Test with real student devices.
- Evaluate 3D performance.
- Validate classroom workflow.
- Fix reliability and usability issues.

## 16. MVP Scope (Do Not Build Everything Initially)

Build these first:

1. School, teacher, and student login.
2. Classrooms and student enrollment.
3. STEM project catalog.
4. 3D asset catalog.
5. Student assembly save/load.
6. Connector and assembly validation.
7. Guided project steps.
8. Student dashboard and progress.
9. Teacher assignment and review.

Defer:
- Microservices.
- Advanced AI tutor.
- Real-time multiplayer assembly.
- Complex physics simulation.
- Multiple hardware vendors.
- Advanced analytics.
- Large-scale content marketplace.

## 17. First Vertical Slice

The first complete workflow should be:

1. Teacher logs in.
2. Teacher creates a classroom.
3. Teacher assigns “Build a Robot Car.”
4. Student logs in and opens the project.
5. Student assembles the robot in the 3D Builder.
6. Backend saves the assembly.
7. Student completes the guided steps.
8. Student submits the project.
9. Teacher reviews the assembly and progress.

This vertical slice will validate the database, API, authentication, school permissions, asset storage, 3D builder persistence, assignment workflow, and teacher dashboard.

## 18. Recommended Backend Development Order

1. Solution structure and dependency boundaries.
2. Database and EF Core configurations.
3. Identity and school isolation.
4. School/classroom/student/teacher management.
5. Project and parts catalog.
6. Asset storage.
7. Assembly save/load.
8. Assembly validation.
9. Assignments and submissions.
10. Dashboard and progress.
11. Blockly programs.
12. Device registration and hardware integration.

## 19. Key Architectural Decisions

| Decision | Recommendation |
|---|---|
| Architecture | Modular monolith |
| API | ASP.NET Core REST |
| Database | SQL Server |
| ORM | EF Core |
| 3D processing | Client-side React Three Fiber |
| 3D files | GLB/glTF in Blob Storage |
| Assembly persistence | JSON snapshot + relational records |
| Tenant model | Shared database with school isolation |
| Real-time | SignalR when required |
| Hardware communication | Client-to-device |
| Visual coding | Blockly |
| Deployment | Azure |
| Initial focus | 3D Builder and guided assembly |

## 20. Final Recommendation

Treat the backend as the **learning and project management system**, and treat the 3D Builder as a specialized engineering application connected to it.

The backend should own:
- Users and schools.
- Project content.
- Asset catalog.
- Saved assemblies.
- Assignments.
- Learning progress.
- Assessments.
- Device records.

The 3D client should own:
- Rendering.
- Camera controls.
- Dragging and transforms.
- Snapping previews.
- Local assembly state.
- Undo/redo.
- Interactive simulation.

This separation will make the platform easier to scale, maintain, test, and eventually support additional 3D clients or mobile applications.
