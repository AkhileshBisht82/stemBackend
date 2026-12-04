namespace STEMApp.Core.Enums
{
    public enum UserRole
    {
        Student = 0,
        Parent = 1,
        Teacher = 2,
        Admin = 3,

        /// <summary>
        /// A school-scoped administrator. Has the same management capabilities as
        /// <see cref="Admin"/> but is restricted to users belonging to their own
        /// <see cref="Entities.User.SchoolName"/>. Must have SchoolName set.
        /// </summary>
        SchoolAdmin = 4,
        CourseAdmin = 5,
        SuperAdmin = 6
    }
    public static class Roles
    {
        public const string AdminGroup = "Admin,SchoolAdmin,CourseAdmin,SuperAdmin"; // other endpoints
        public const string TopAdmins = "Admin,SuperAdmin";                         // this list only
        public const string CourseAssigners = "Admin,SchoolAdmin,CourseAdmin,SuperAdmin,Teacher"; // can assign/review student courses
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
