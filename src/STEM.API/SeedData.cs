using STEM.Application;
using STEM.Domain;
namespace STEM.API;
public static class SeedData
{
    public static readonly Guid SchoolId = Guid.Parse("11111111-1111-1111-1111-111111111111"); public static readonly Guid TeacherId = Guid.Parse("22222222-2222-2222-2222-222222222222"); public static readonly Guid StudentId = Guid.Parse("33333333-3333-3333-3333-333333333333"); public static readonly Guid ChassisId = Guid.Parse("44444444-4444-4444-4444-444444444444"); public static readonly Guid WheelId = Guid.Parse("55555555-5555-5555-5555-555555555555"); public static readonly Guid RobotCarId = Guid.Parse("66666666-6666-6666-6666-666666666666");
    public static void Populate(InMemoryPlatformStore s) { s.Users[TeacherId] = new(TeacherId, SchoolId, "Taylor Teacher", UserRole.Teacher); s.Users[StudentId] = new(StudentId, SchoolId, "Alex Student", UserRole.Student); s.Projects[RobotCarId] = new(RobotCarId, "Build a Robot Car", "Build a basic two-wheel robot car.", 5, 8, [new(ChassisId, 1), new(WheelId, 2)], [new(Guid.NewGuid(), 1, "Add the chassis", "{}"), new(Guid.NewGuid(), 2, "Attach both wheels", "{}")]); }
}
