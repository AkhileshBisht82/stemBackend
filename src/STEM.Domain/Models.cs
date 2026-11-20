namespace STEM.Domain;

public enum UserRole { PlatformAdmin, SchoolAdmin, Teacher, Student }
public enum AssignmentStatus { Draft, Published, Closed }
public enum AssemblyStatus { Draft, Submitted }

public sealed record School(Guid Id, string Name);
public sealed record User(Guid Id, Guid SchoolId, string DisplayName, UserRole Role);
public sealed record Classroom(Guid Id, Guid SchoolId, string Name, int Grade, string AcademicYear, Guid TeacherId);
public sealed record ProjectPart(Guid PartId, int Quantity);
public sealed record ProjectStep(Guid Id, int StepNumber, string Title, string ValidationJson);
public sealed record Project(Guid Id, string Title, string Description, int GradeMin, int GradeMax, IReadOnlyList<ProjectPart> RequiredParts, IReadOnlyList<ProjectStep> Steps);
public sealed record Part(Guid Id, string Name, string Category, string AssetKey, string Version, IReadOnlySet<string> ConnectorTypes);
public sealed record AssemblyPart(string InstanceId, Guid PartId, string TransformJson);
public sealed record AssemblyConnection(string PartInstanceA, string ConnectorA, string PartInstanceB, string ConnectorB, string Type);
public sealed record AssemblySnapshot(int SchemaVersion, IReadOnlyList<AssemblyPart> Parts, IReadOnlyList<AssemblyConnection> Connections);
public sealed record StudentAssembly(Guid Id, Guid SchoolId, Guid StudentId, Guid ProjectId, Guid? AssignmentId, AssemblyStatus Status, int Version, AssemblySnapshot Snapshot, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
public sealed record Assignment(Guid Id, Guid SchoolId, Guid ClassroomId, Guid TeacherId, Guid ProjectId, string Title, DateTimeOffset? DueAt, AssignmentStatus Status);
public sealed record AssignmentSubmission(Guid Id, Guid AssignmentId, Guid StudentId, Guid AssemblyId, DateTimeOffset SubmittedAt);
