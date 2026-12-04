using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using STEMApp.Core.Entities;
using STEMApp.Core.Enums;
using STEMApp.Core.Interfaces;

namespace STEMApp.Infrastructure.Data
{
    public static class SeedData
    {
        private static readonly Guid DemoParentId = Guid.Parse("10000000-0000-0000-0000-000000000001");
        private static readonly Guid DemoStudentId = Guid.Parse("10000000-0000-0000-0000-000000000002");
        private static readonly Guid DemoSecondStudentId = Guid.Parse("10000000-0000-0000-0000-000000000003");
        private static readonly Guid DemoTeacherId = Guid.Parse("10000000-0000-0000-0000-000000000004");
        private static readonly Guid DemoClassroomId = Guid.Parse("20000000-0000-0000-0000-000000000001");
        private static readonly Guid DemoEnrollmentId = Guid.Parse("20000000-0000-0000-0000-000000000002");
        private static readonly Guid DemoSecondEnrollmentId = Guid.Parse("20000000-0000-0000-0000-000000000003");
        private static readonly Guid DemoModelProgressId = Guid.Parse("30000000-0000-0000-0000-000000000001");
        private static readonly Guid DemoLessonProgressId = Guid.Parse("30000000-0000-0000-0000-000000000002");
        private static readonly Guid DemoCourseProgressId = Guid.Parse("30000000-0000-0000-0000-000000000003");
        private static readonly Guid DemoProjectId = Guid.Parse("40000000-0000-0000-0000-000000000001");
        private static readonly Guid DemoUserKitId = Guid.Parse("50000000-0000-0000-0000-000000000001");
        private static readonly Guid DemoBadgeId = Guid.Parse("60000000-0000-0000-0000-000000000001");
        private static readonly Guid DemoBadgeEarnedId = Guid.Parse("60000000-0000-0000-0000-000000000002");

        public static async Task InitializeAsync(IUnitOfWork uow)
        {
            var existingKits = await uow.Kits.GetAllAsync();
            if (existingKits.Count == 0)
            {
                // ===== Kits =====
                var robotMaster = new Kit
                {
                    Sku = "MKZ-RM-PREM",
                    Name = "Robot Master Premium",
                    Description = "200+ models, 600+ parts, 2 motors, 2 sensors. Full Scratch 3.0 programming.",
                    Series = "Robot Master",
                    Type = KitType.Programmable,
                    MinAge = 6,
                    MaxAge = 14,
                    PartCount = 600,
                    ModelCount = 200,
                    MotorCount = 2,
                    SensorCount = 2,
                    SupportsScratchJr = false,
                    SupportsScratch3 = true,
                    ActivationCodePrefix = "RMP",
                    CoverImageUrl = "https://example.com/robot-master.jpg"
                };

                var superBot = new Kit
                {
                    Sku = "MKZ-SB-26",
                    Name = "SuperBot 26-in-1",
                    Description = "26 pre-designed models with graphical programming.",
                    Series = "SuperBot",
                    Type = KitType.Programmable,
                    MinAge = 6,
                    MaxAge = 12,
                    PartCount = 400,
                    ModelCount = 26,
                    MotorCount = 2,
                    SensorCount = 2,
                    SupportsScratchJr = false,
                    SupportsScratch3 = true,
                    ActivationCodePrefix = "SB",
                    CoverImageUrl = "https://example.com/superbot.jpg"
                };

                var smartRobot = new Kit
                {
                    Sku = "MKZ-SR-JR",
                    Name = "Smart Robot Premium (Scratch Jr)",
                    Description = "Perfect for younger kids. Scratch Jr + 200 models.",
                    Series = "Smart Robot",
                    Type = KitType.Programmable,
                    MinAge = 5,
                    MaxAge = 9,
                    PartCount = 400,
                    ModelCount = 200,
                    MotorCount = 1,
                    SensorCount = 1,
                    SupportsScratchJr = true,
                    SupportsScratch3 = false,
                    ActivationCodePrefix = "SRJ",
                    CoverImageUrl = "https://example.com/smart-robot.jpg"
                };

                await uow.Kits.AddAsync(robotMaster);
                await uow.Kits.AddAsync(superBot);
                await uow.Kits.AddAsync(smartRobot);

                // ===== Sample Models =====
                var dino = new BuildingModel
                {
                    KitId = robotMaster.Id,
                    Name = "T-Rex Robot",
                    Description = "Walk and roar with sensor-based obstacle avoidance.",
                    Category = "Animal",
                    Difficulty = DifficultyLevel.Intermediate,
                    EstimatedMinutes = 45,
                    StepCount = 28,
                    IsFeatured = true,
                    SortOrder = 1,
                    ThumbnailUrl = "https://example.com/trex-thumb.jpg"
                };

                var car = new BuildingModel
                {
                    KitId = robotMaster.Id,
                    Name = "Racing Car",
                    Description = "Fast remote-controlled car with line following.",
                    Category = "Vehicle",
                    Difficulty = DifficultyLevel.Beginner,
                    EstimatedMinutes = 25,
                    StepCount = 18,
                    IsFeatured = true,
                    SortOrder = 2
                };

                var superBotRobot = new BuildingModel
                {
                    KitId = superBot.Id,
                    Name = "SuperBot Walker",
                    Description = "A walking robot built from the SuperBot 26-in-1 kit.",
                    Category = "Robot",
                    Difficulty = DifficultyLevel.Beginner,
                    EstimatedMinutes = 30,
                    StepCount = 20,
                    IsFeatured = true,
                    SortOrder = 1,
                    ThumbnailUrl = "https://example.com/superbot-walker-thumb.jpg"
                };

                var smartRobotBuddy = new BuildingModel
                {
                    KitId = smartRobot.Id,
                    Name = "Smart Robot Buddy",
                    Description = "A friendly beginner robot for ScratchJr programming.",
                    Category = "Robot",
                    Difficulty = DifficultyLevel.Beginner,
                    EstimatedMinutes = 20,
                    StepCount = 15,
                    IsFeatured = true,
                    SortOrder = 1,
                    ThumbnailUrl = "https://example.com/smart-robot-buddy-thumb.jpg"
                };

                await uow.BuildingModels.AddAsync(dino);
                await uow.BuildingModels.AddAsync(car);
                await uow.BuildingModels.AddAsync(superBotRobot);
                await uow.BuildingModels.AddAsync(smartRobotBuddy);

                // Sample steps for SuperBot Walker
                for (int i = 1; i <= 3; i++)
                {
                    await uow.InstructionSteps.AddAsync(new InstructionStep
                    {
                        BuildingModelId = superBotRobot.Id,
                        StepNumber = i,
                        Title = $"Step {i}",
                        Description = $"Assemble part group {i} of the SuperBot Walker.",
                        ImageUrl = $"https://example.com/superbot-walker-step-{i}.jpg"
                    });
                }

                // Sample steps for Smart Robot Buddy
                for (int i = 1; i <= 3; i++)
                {
                    await uow.InstructionSteps.AddAsync(new InstructionStep
                    {
                        BuildingModelId = smartRobotBuddy.Id,
                        StepNumber = i,
                        Title = $"Step {i}",
                        Description = $"Assemble part group {i} of the Smart Robot Buddy.",
                        ImageUrl = $"https://example.com/smart-robot-buddy-step-{i}.jpg"
                    });
                }

                // Sample steps for T-Rex
                for (int i = 1; i <= 5; i++)
                {
                    await uow.InstructionSteps.AddAsync(new InstructionStep
                    {
                        BuildingModelId = dino.Id,
                        StepNumber = i,
                        Title = $"Step {i}",
                        Description = $"Assemble part group {i} of the T-Rex body.",
                        ImageUrl = $"https://example.com/trex-step-{i}.jpg"
                    });
                }

                // ===== Courses (interconnected with Kits via KitId) =====
                var mechCourse = new Course
                {
                    KitId = robotMaster.Id,
                    Title = "Mechanics & Structure",
                    Description = "Learn levers, gears, center of gravity.",
                    Level = CourseLevel.Level1_Mechanics,
                    Category = "Mechanics",
                    TotalLessons = 7,
                    EstimatedHours = 3,
                    IsFree = true,
                    SortOrder = 1,
                    ActivationCode = "MECH01"
                };

                var poweredCourse = new Course
                {
                    KitId = robotMaster.Id,
                    Title = "Powered Machines",
                    Description = "Motors, gear ratios and powered mechanisms.",
                    Level = CourseLevel.Level2_PoweredMachines,
                    Category = "Powered Machines",
                    TotalLessons = 6,
                    EstimatedHours = 4,
                    IsFree = false,
                    SortOrder = 2,
                    ActivationCode = "POWR02"
                };

                var progCourse = new Course
                {
                    KitId = robotMaster.Id,
                    Title = "Scratch Programming",
                    Description = "Loops, variables, sensors and conditions.",
                    Level = CourseLevel.Level3_Programming,
                    Category = "Programming",
                    TotalLessons = 8,
                    EstimatedHours = 5,
                    IsFree = false,
                    SortOrder = 3,
                    ActivationCode = "PROG03"
                };

                var superBotMechCourse = new Course
                {
                    KitId = superBot.Id,
                    Title = "SuperBot Mechanics Basics",
                    Description = "Build the 26 pre-designed SuperBot models and learn core mechanics.",
                    Level = CourseLevel.Level1_Mechanics,
                    Category = "Mechanics",
                    TotalLessons = 5,
                    EstimatedHours = 2,
                    IsFree = true,
                    SortOrder = 1,
                    ActivationCode = "SB-MECH01"
                };

                var superBotProgCourse = new Course
                {
                    KitId = superBot.Id,
                    Title = "SuperBot Graphical Programming",
                    Description = "Program the SuperBot using graphical, block-based coding.",
                    Level = CourseLevel.Level3_Programming,
                    Category = "Programming",
                    TotalLessons = 6,
                    EstimatedHours = 3,
                    IsFree = false,
                    SortOrder = 2,
                    ActivationCode = "SB-PROG02"
                };

                var smartRobotCourse = new Course
                {
                    KitId = smartRobot.Id,
                    Title = "Smart Robot ScratchJr Adventures",
                    Description = "Beginner-friendly building and ScratchJr programming for younger kids.",
                    Level = CourseLevel.Level1_Mechanics,
                    Category = "Mechanics",
                    TotalLessons = 5,
                    EstimatedHours = 2,
                    IsFree = true,
                    SortOrder = 1,
                    ActivationCode = "SRJ-MECH01"
                };

                await uow.Courses.AddAsync(mechCourse);
                await uow.Courses.AddAsync(poweredCourse);
                await uow.Courses.AddAsync(progCourse);
                await uow.Courses.AddAsync(superBotMechCourse);
                await uow.Courses.AddAsync(superBotProgCourse);
                await uow.Courses.AddAsync(smartRobotCourse);

                // Sample lessons for the Mechanics & Structure course (Robot Master)
                for (int i = 1; i <= 3; i++)
                {
                    await uow.Lessons.AddAsync(new Lesson
                    {
                        CourseId = mechCourse.Id,
                        Title = $"Lesson {i}: Basics of Structure",
                        Description = $"Introduction to mechanical principles - part {i}",
                        LessonNumber = i,
                        VideoDurationSeconds = 600 + i * 60,
                        IsPreview = i == 1
                    });
                }

                // Sample lessons for the Powered Machines course (Robot Master)
                for (int i = 1; i <= 2; i++)
                {
                    await uow.Lessons.AddAsync(new Lesson
                    {
                        CourseId = poweredCourse.Id,
                        Title = $"Lesson {i}: Gears and Motors",
                        Description = $"Powered mechanisms fundamentals - part {i}",
                        LessonNumber = i,
                        VideoDurationSeconds = 540 + i * 60,
                        IsPreview = i == 1
                    });
                }

                // Sample lessons for the Scratch Programming course (Robot Master)
                for (int i = 1; i <= 2; i++)
                {
                    await uow.Lessons.AddAsync(new Lesson
                    {
                        CourseId = progCourse.Id,
                        Title = $"Lesson {i}: Scratch Fundamentals",
                        Description = $"Loops, variables and sensors - part {i}",
                        LessonNumber = i,
                        VideoDurationSeconds = 660 + i * 60,
                        IsPreview = i == 1
                    });
                }

                // Sample lessons for the SuperBot Mechanics course
                for (int i = 1; i <= 2; i++)
                {
                    await uow.Lessons.AddAsync(new Lesson
                    {
                        CourseId = superBotMechCourse.Id,
                        Title = $"Lesson {i}: Building Your SuperBot",
                        Description = $"Assembling the SuperBot kit - part {i}",
                        LessonNumber = i,
                        VideoDurationSeconds = 480 + i * 60,
                        IsPreview = i == 1
                    });
                }

                // Sample lessons for the SuperBot Programming course
                for (int i = 1; i <= 2; i++)
                {
                    await uow.Lessons.AddAsync(new Lesson
                    {
                        CourseId = superBotProgCourse.Id,
                        Title = $"Lesson {i}: Graphical Programming Basics",
                        Description = $"Block-based coding for the SuperBot - part {i}",
                        LessonNumber = i,
                        VideoDurationSeconds = 540 + i * 60,
                        IsPreview = i == 1
                    });
                }

                // Sample lessons for the Smart Robot course
                for (int i = 1; i <= 2; i++)
                {
                    await uow.Lessons.AddAsync(new Lesson
                    {
                        CourseId = smartRobotCourse.Id,
                        Title = $"Lesson {i}: ScratchJr Basics",
                        Description = $"Introductory programming for young learners - part {i}",
                        LessonNumber = i,
                        VideoDurationSeconds = 420 + i * 60,
                        IsPreview = i == 1
                    });
                }

                await uow.SaveChangesAsync();
            }

            await SeedDashboardDataAsync(uow);
        }

        private static async Task SeedDashboardDataAsync(IUnitOfWork uow)
        {
            const string demoPassword = "Demo123!";
            var parent = await EnsureUserAsync(uow, new User
            {
                Id = DemoParentId,
                FullName = "Demo Parent",
                Email = "demo.parent@example.com",
                PasswordHash = HashPassword(demoPassword),
                Role = UserRole.Parent,
                IsEmailVerified = true
            });
            var student = await EnsureUserAsync(uow, new User
            {
                Id = DemoStudentId,
                FullName = "Alex Student",
                Email = "demo.student@example.com",
                PasswordHash = HashPassword(demoPassword),
                Role = UserRole.Student,
                Age = 10,
                ParentId = parent.Id,
                ParentalConsentGiven = true,
                IsEmailVerified = true
            });
            var secondStudent = await EnsureUserAsync(uow, new User
            {
                Id = DemoSecondStudentId,
                FullName = "Sam Student",
                Email = "demo.student2@example.com",
                PasswordHash = HashPassword(demoPassword),
                Role = UserRole.Student,
                Age = 11,
                IsEmailVerified = true
            });
            var teacher = await EnsureUserAsync(uow, new User
            {
                Id = DemoTeacherId,
                FullName = "Taylor Teacher",
                Email = "demo.teacher@example.com",
                PasswordHash = HashPassword(demoPassword),
                Role = UserRole.Teacher,
                IsEmailVerified = true
            });
            await uow.SaveChangesAsync();

            var kits = await uow.Kits.FindAsync(kit => kit.Sku == "MKZ-RM-PREM");
            var robotMaster = kits.FirstOrDefault()
                ?? throw new InvalidOperationException("The Robot Master demo kit was not found.");
            var models = await uow.BuildingModels.FindAsync(model => model.Name == "T-Rex Robot");
            var dino = models.FirstOrDefault()
                ?? throw new InvalidOperationException("The T-Rex demo model was not found.");
            var courses = await uow.Courses.FindAsync(course => course.ActivationCode == "MECH01");
            var mechanicsCourse = courses.FirstOrDefault()
                ?? throw new InvalidOperationException("The Mechanics demo course was not found.");
            var lessons = await uow.Lessons.FindAsync(lesson => lesson.CourseId == mechanicsCourse.Id);
            var firstLesson = lessons.OrderBy(lesson => lesson.LessonNumber).FirstOrDefault()
                ?? throw new InvalidOperationException("The demo lesson was not found.");

            await EnsureEntityAsync(uow.Classrooms, new Classroom
            {
                Id = DemoClassroomId,
                TeacherId = teacher.Id,
                Name = "Demo Robotics Class"
            });
            await EnsureEntityAsync(uow.ClassroomStudents, new ClassroomStudent
            {
                Id = DemoEnrollmentId,
                ClassroomId = DemoClassroomId,
                StudentId = student.Id
            });
            await EnsureEntityAsync(uow.ClassroomStudents, new ClassroomStudent
            {
                Id = DemoSecondEnrollmentId,
                ClassroomId = DemoClassroomId,
                StudentId = secondStudent.Id
            });
            await EnsureEntityAsync(uow.UserKits, new UserKit
            {
                Id = DemoUserKitId,
                UserId = student.Id,
                KitId = robotMaster.Id,
                ActivationCode = "RMP-DEMO-001",
                FirmwareVersion = "1.0.0",
                ActivatedAt = DateTime.UtcNow.AddDays(-14),
                LastConnectedAt = DateTime.UtcNow.AddHours(-3)
            });
            await EnsureEntityAsync(uow.UserProgresses, new UserProgress
            {
                Id = DemoModelProgressId,
                UserId = student.Id,
                Type = ProgressType.ModelBuild,
                BuildingModelId = dino.Id,
                CompletedSteps = 28,
                TotalSteps = 28,
                Percentage = 100,
                IsCompleted = true,
                CompletedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddDays(-2),
                TimeSpentSeconds = 1800
            });
            await EnsureEntityAsync(uow.UserProgresses, new UserProgress
            {
                Id = DemoLessonProgressId,
                UserId = student.Id,
                Type = ProgressType.Lesson,
                CourseId = mechanicsCourse.Id,
                LessonId = firstLesson.Id,
                CompletedSteps = 4,
                TotalSteps = 5,
                Percentage = 80,
                IsCompleted = false,
                UpdatedAt = DateTime.UtcNow.AddHours(-5),
                TimeSpentSeconds = 900
            });
            await EnsureEntityAsync(uow.UserProgresses, new UserProgress
            {
                Id = DemoCourseProgressId,
                UserId = secondStudent.Id,
                Type = ProgressType.Course,
                CourseId = mechanicsCourse.Id,
                CompletedSteps = 2,
                TotalSteps = 7,
                Percentage = 28.57m,
                IsCompleted = false,
                UpdatedAt = DateTime.UtcNow.AddDays(-1),
                TimeSpentSeconds = 1200
            });
            await EnsureEntityAsync(uow.Projects, new Project
            {
                Id = DemoProjectId,
                UserId = student.Id,
                KitId = robotMaster.Id,
                BuildingModelId = dino.Id,
                Title = "T-Rex Roar Sequence",
                Description = "A demo Scratch project for the T-Rex robot.",
                Mode = ProgrammingMode.Scratch3,
                BlocksJson = "{\"blocks\":[]}",
                IsPublic = true,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            });
            await EnsureEntityAsync(uow.Badges, new Badge
            {
                Id = DemoBadgeId,
                Code = "FIRST-BUILD",
                Name = "First Build",
                Description = "Completed your first robot build.",
                IconUrl = "https://example.com/badges/first-build.png",
                Category = "Building",
                Points = 50
            });
            await EnsureEntityAsync(uow.BadgeEarneds, new BadgeEarned
            {
                Id = DemoBadgeEarnedId,
                UserId = student.Id,
                BadgeId = DemoBadgeId,
                EarnedAt = DateTime.UtcNow.AddDays(-2)
            });

            await uow.SaveChangesAsync();
        }

        private static async Task<User> EnsureUserAsync(IUnitOfWork uow, User user)
        {
            var existing = await uow.Users.GetByIdAsync(user.Id);
            if (existing != null)
                return existing;

            var emailMatch = await uow.Users.FindAsync(existingUser => existingUser.Email == user.Email);
            if (emailMatch.Count > 0)
                throw new InvalidOperationException($"Cannot seed demo user '{user.Email}' because that email is already in use.");

            await uow.Users.AddAsync(user);
            return user;
        }

        private static async Task EnsureEntityAsync<T>(IRepository<T> repository, T entity)
            where T : BaseEntity
        {
            if (await repository.GetByIdAsync(entity.Id) == null)
                await repository.AddAsync(entity);
        }

        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password + "STEM_SALT_2026"));
            return Convert.ToBase64String(bytes);
        }
    }
}
