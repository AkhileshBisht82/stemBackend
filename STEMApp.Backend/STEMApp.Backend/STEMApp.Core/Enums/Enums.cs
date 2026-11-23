namespace STEMApp.Core.Enums
{
    public enum UserRole
    {
        student = 0,
        Parent = 1,
        Teacher = 2,
        Admin = 3
    }

    public enum KitType
    {
        Mechanical = 0,
        SmartMotor = 1,
        Programmable = 2,
        Competition = 3
    }

    public enum DifficultyLevel
    {
        Beginner = 1,
        Intermediate = 2,
        Advanced = 3
    }

    public enum CourseLevel
    {
        Level1_Mechanics = 1,
        Level2_PoweredMachines = 2,
        Level3_Programming = 3
    }

    public enum ProgrammingMode
    {
        ScratchJr = 0,
        Scratch3 = 1,
        Blockly = 2
    }

    public enum ProgressType
    {
        ModelBuild = 0,
        Course = 1,
        Lesson = 2
    }

    public enum RelationshipStatus
    {
        Pending = 0,
        Active = 1,
        Rejected = 2,
        Revoked = 3
    }
}
