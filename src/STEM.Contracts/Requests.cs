namespace STEM.Contracts;

public sealed record CreateClassroomRequest(string Name, int Grade, string AcademicYear);
public sealed record EnrollStudentRequest(Guid StudentId);
public sealed record CreateAssemblyRequest(Guid ProjectId, Guid? AssignmentId, AssemblySnapshotDto Snapshot);
public sealed record UpdateAssemblyRequest(int ExpectedVersion, AssemblySnapshotDto Snapshot);
public sealed record AssemblySnapshotDto(int SchemaVersion, IReadOnlyList<AssemblyPartDto> Parts, IReadOnlyList<AssemblyConnectionDto> Connections);
public sealed record AssemblyPartDto(string InstanceId, Guid PartId, string TransformJson);
public sealed record AssemblyConnectionDto(string PartInstanceA, string ConnectorA, string PartInstanceB, string ConnectorB, string Type);
public sealed record CreateAssignmentRequest(Guid ClassroomId, Guid ProjectId, string Title, DateTimeOffset? DueAt);
public sealed record ValidationResponse(bool IsValid, IReadOnlyList<string> Errors, IReadOnlyList<int> CompletedStepNumbers);
public sealed record DashboardResponse(string DisplayName, int CompletedProjects, int ActiveAssignments, IReadOnlyList<DashboardAssignmentDto> Assignments);
public sealed record DashboardAssignmentDto(Guid AssignmentId, string Title, string ProjectTitle, DateTimeOffset? DueAt, bool Submitted);
