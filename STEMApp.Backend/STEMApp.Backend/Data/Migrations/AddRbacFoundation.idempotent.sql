IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE TABLE [Badges] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(max) NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [IconUrl] nvarchar(max) NOT NULL,
        [Category] nvarchar(max) NOT NULL,
        [Points] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_Badges] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE TABLE [Kits] (
        [Id] uniqueidentifier NOT NULL,
        [Sku] nvarchar(100) NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [Series] nvarchar(max) NOT NULL,
        [Type] int NOT NULL,
        [MinAge] int NOT NULL,
        [MaxAge] int NOT NULL,
        [PartCount] int NOT NULL,
        [ModelCount] int NOT NULL,
        [CoverImageUrl] nvarchar(max) NULL,
        [ActivationCodePrefix] nvarchar(max) NULL,
        [IsActive] bit NOT NULL,
        [MotorCount] int NOT NULL,
        [SensorCount] int NOT NULL,
        [HasBluetooth] bit NOT NULL,
        [SupportsScratchJr] bit NOT NULL,
        [SupportsScratch3] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_Kits] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE TABLE [Users] (
        [Id] uniqueidentifier NOT NULL,
        [FullName] nvarchar(100) NOT NULL,
        [Email] nvarchar(320) NOT NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        [Role] int NOT NULL,
        [Age] int NULL,
        [AvatarUrl] nvarchar(max) NULL,
        [IsEmailVerified] bit NOT NULL,
        [ParentalConsentGiven] bit NOT NULL,
        [ParentId] uniqueidentifier NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Users_Users_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE TABLE [BuildingModels] (
        [Id] uniqueidentifier NOT NULL,
        [KitId] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [Category] nvarchar(max) NOT NULL,
        [Difficulty] int NOT NULL,
        [EstimatedMinutes] int NOT NULL,
        [StepCount] int NOT NULL,
        [ThumbnailUrl] nvarchar(max) NULL,
        [CoverImageUrl] nvarchar(max) NULL,
        [Model3DUrl] nvarchar(max) NULL,
        [SortOrder] int NOT NULL,
        [IsFeatured] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_BuildingModels] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BuildingModels_Kits_KitId] FOREIGN KEY ([KitId]) REFERENCES [Kits] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE TABLE [Courses] (
        [Id] uniqueidentifier NOT NULL,
        [KitId] uniqueidentifier NULL,
        [Title] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [Level] int NOT NULL,
        [Category] nvarchar(max) NOT NULL,
        [TotalLessons] int NOT NULL,
        [EstimatedHours] int NOT NULL,
        [CoverImageUrl] nvarchar(max) NULL,
        [ActivationCode] nvarchar(max) NULL,
        [IsFree] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_Courses] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Courses_Kits_KitId] FOREIGN KEY ([KitId]) REFERENCES [Kits] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE TABLE [BadgeEarneds] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [BadgeId] uniqueidentifier NOT NULL,
        [EarnedAt] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_BadgeEarneds] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BadgeEarneds_Badges_BadgeId] FOREIGN KEY ([BadgeId]) REFERENCES [Badges] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BadgeEarneds_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE TABLE [Classrooms] (
        [Id] uniqueidentifier NOT NULL,
        [TeacherId] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_Classrooms] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Classrooms_Users_TeacherId] FOREIGN KEY ([TeacherId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE TABLE [UserKits] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [KitId] uniqueidentifier NOT NULL,
        [ActivationCode] nvarchar(max) NOT NULL,
        [ActivatedAt] datetime2 NOT NULL,
        [DeviceId] nvarchar(max) NULL,
        [FirmwareVersion] nvarchar(max) NULL,
        [LastConnectedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_UserKits] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserKits_Kits_KitId] FOREIGN KEY ([KitId]) REFERENCES [Kits] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_UserKits_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE TABLE [InstructionSteps] (
        [Id] uniqueidentifier NOT NULL,
        [BuildingModelId] uniqueidentifier NOT NULL,
        [StepNumber] int NOT NULL,
        [Title] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [ImageUrl] nvarchar(max) NULL,
        [VideoUrl] nvarchar(max) NULL,
        [PartsJson] nvarchar(max) NULL,
        [HighlightPartsJson] nvarchar(max) NULL,
        [CameraAngle] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_InstructionSteps] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InstructionSteps_BuildingModels_BuildingModelId] FOREIGN KEY ([BuildingModelId]) REFERENCES [BuildingModels] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE TABLE [Projects] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [KitId] uniqueidentifier NULL,
        [BuildingModelId] uniqueidentifier NULL,
        [Title] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NULL,
        [Mode] int NOT NULL,
        [BlocksJson] nvarchar(max) NOT NULL,
        [Bytecode] nvarchar(max) NULL,
        [ThumbnailUrl] nvarchar(max) NULL,
        [IsPublic] bit NOT NULL,
        [IsFeatured] bit NOT NULL,
        [LikeCount] int NOT NULL,
        [RemixCount] int NOT NULL,
        [OriginalProjectId] uniqueidentifier NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_Projects] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Projects_BuildingModels_BuildingModelId] FOREIGN KEY ([BuildingModelId]) REFERENCES [BuildingModels] ([Id]),
        CONSTRAINT [FK_Projects_Kits_KitId] FOREIGN KEY ([KitId]) REFERENCES [Kits] ([Id]),
        CONSTRAINT [FK_Projects_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE TABLE [Lessons] (
        [Id] uniqueidentifier NOT NULL,
        [CourseId] uniqueidentifier NOT NULL,
        [Title] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [LessonNumber] int NOT NULL,
        [VideoUrl] nvarchar(max) NULL,
        [VideoDurationSeconds] int NOT NULL,
        [ThumbnailUrl] nvarchar(max) NULL,
        [ContentMarkdown] nvarchar(max) NULL,
        [ChallengeJson] nvarchar(max) NULL,
        [IsPreview] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_Lessons] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Lessons_Courses_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [Courses] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE TABLE [ClassroomStudents] (
        [Id] uniqueidentifier NOT NULL,
        [ClassroomId] uniqueidentifier NOT NULL,
        [StudentId] uniqueidentifier NOT NULL,
        [EnrolledAt] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_ClassroomStudents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ClassroomStudents_Classrooms_ClassroomId] FOREIGN KEY ([ClassroomId]) REFERENCES [Classrooms] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ClassroomStudents_Users_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE TABLE [UserProgresses] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Type] int NOT NULL,
        [BuildingModelId] uniqueidentifier NULL,
        [CourseId] uniqueidentifier NULL,
        [LessonId] uniqueidentifier NULL,
        [CompletedSteps] int NOT NULL,
        [TotalSteps] int NOT NULL,
        [Percentage] decimal(18,2) NOT NULL,
        [IsCompleted] bit NOT NULL,
        [CompletedAt] datetime2 NULL,
        [TimeSpentSeconds] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_UserProgresses] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserProgresses_BuildingModels_BuildingModelId] FOREIGN KEY ([BuildingModelId]) REFERENCES [BuildingModels] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_UserProgresses_Courses_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [Courses] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_UserProgresses_Lessons_LessonId] FOREIGN KEY ([LessonId]) REFERENCES [Lessons] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_UserProgresses_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BadgeEarneds_BadgeId] ON [BadgeEarneds] ([BadgeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BadgeEarneds_UserId] ON [BadgeEarneds] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BuildingModels_KitId] ON [BuildingModels] ([KitId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Classrooms_TeacherId] ON [Classrooms] ([TeacherId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ClassroomStudents_ClassroomId_StudentId] ON [ClassroomStudents] ([ClassroomId], [StudentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ClassroomStudents_StudentId] ON [ClassroomStudents] ([StudentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Courses_KitId] ON [Courses] ([KitId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_InstructionSteps_BuildingModelId] ON [InstructionSteps] ([BuildingModelId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Kits_Sku] ON [Kits] ([Sku]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Lessons_CourseId] ON [Lessons] ([CourseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Projects_BuildingModelId] ON [Projects] ([BuildingModelId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Projects_KitId] ON [Projects] ([KitId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Projects_UserId] ON [Projects] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserKits_KitId] ON [UserKits] ([KitId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserKits_UserId] ON [UserKits] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserProgresses_BuildingModelId] ON [UserProgresses] ([BuildingModelId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserProgresses_CourseId] ON [UserProgresses] ([CourseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserProgresses_LessonId] ON [UserProgresses] ([LessonId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserProgresses_UserId] ON [UserProgresses] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Users_ParentId] ON [Users] ([ParentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119091023_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261119091023_InitialCreate', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119102319_AddEmailVerification'
)
BEGIN
    ALTER TABLE [Users] ADD [EmailVerificationAttempts] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119102319_AddEmailVerification'
)
BEGIN
    ALTER TABLE [Users] ADD [EmailVerificationCodeHash] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119102319_AddEmailVerification'
)
BEGIN
    ALTER TABLE [Users] ADD [EmailVerificationExpiresAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119102319_AddEmailVerification'
)
BEGIN
    ALTER TABLE [Users] ADD [EmailVerificationLastSentAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119102319_AddEmailVerification'
)
BEGIN
    UPDATE [Users] SET [IsEmailVerified] = 1
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119102319_AddEmailVerification'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261119102319_AddEmailVerification', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121065003_AddStudentSchoolInformation'
)
BEGIN
    ALTER TABLE [Users] ADD [SchoolAddress] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121065003_AddStudentSchoolInformation'
)
BEGIN
    ALTER TABLE [Users] ADD [SchoolName] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121065003_AddStudentSchoolInformation'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261121065003_AddStudentSchoolInformation', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123050541_AddParentStudentRelationships'
)
BEGIN
    CREATE TABLE [ParentStudentRelationships] (
        [Id] uniqueidentifier NOT NULL,
        [ParentUserId] uniqueidentifier NOT NULL,
        [StudentUserId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [RequestedAt] datetime2 NOT NULL,
        [RespondedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_ParentStudentRelationships] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ParentStudentRelationships_Users_ParentUserId] FOREIGN KEY ([ParentUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ParentStudentRelationships_Users_StudentUserId] FOREIGN KEY ([StudentUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123050541_AddParentStudentRelationships'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ParentStudentRelationships_ParentUserId_StudentUserId] ON [ParentStudentRelationships] ([ParentUserId], [StudentUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123050541_AddParentStudentRelationships'
)
BEGIN
    CREATE INDEX [IX_ParentStudentRelationships_StudentUserId] ON [ParentStudentRelationships] ([StudentUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123050541_AddParentStudentRelationships'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261123050541_AddParentStudentRelationships', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123054805_ChangePhoneNumberToNumeric'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'PhoneNumber');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [Users] ALTER COLUMN [PhoneNumber] bigint NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123054805_ChangePhoneNumberToNumeric'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261123054805_ChangePhoneNumberToNumeric', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123055424_RevertPhoneNumberToString'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'PhoneNumber');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [Users] ALTER COLUMN [PhoneNumber] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123055424_RevertPhoneNumberToString'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261123055424_RevertPhoneNumberToString', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123064012_AddTeacherIdToUser'
)
BEGIN
    ALTER TABLE [Users] ADD [TeacherId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123064012_AddTeacherIdToUser'
)
BEGIN
    CREATE INDEX [IX_Users_TeacherId] ON [Users] ([TeacherId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123064012_AddTeacherIdToUser'
)
BEGIN
    ALTER TABLE [Users] ADD CONSTRAINT [FK_Users_Users_TeacherId] FOREIGN KEY ([TeacherId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123064012_AddTeacherIdToUser'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261123064012_AddTeacherIdToUser', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123103539_AddStudentCourseAccessAndAdminFeatures'
)
BEGIN
    CREATE TABLE [StudentCourseAccesses] (
        [Id] uniqueidentifier NOT NULL,
        [StudentId] uniqueidentifier NOT NULL,
        [CourseId] uniqueidentifier NOT NULL,
        [GrantedByAdminId] uniqueidentifier NULL,
        [GrantedAt] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_StudentCourseAccesses] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_StudentCourseAccesses_Courses_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [Courses] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_StudentCourseAccesses_Users_GrantedByAdminId] FOREIGN KEY ([GrantedByAdminId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_StudentCourseAccesses_Users_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123103539_AddStudentCourseAccessAndAdminFeatures'
)
BEGIN
    CREATE INDEX [IX_StudentCourseAccesses_CourseId] ON [StudentCourseAccesses] ([CourseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123103539_AddStudentCourseAccessAndAdminFeatures'
)
BEGIN
    CREATE INDEX [IX_StudentCourseAccesses_GrantedByAdminId] ON [StudentCourseAccesses] ([GrantedByAdminId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123103539_AddStudentCourseAccessAndAdminFeatures'
)
BEGIN
    CREATE UNIQUE INDEX [IX_StudentCourseAccesses_StudentId_CourseId] ON [StudentCourseAccesses] ([StudentId], [CourseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261123103539_AddStudentCourseAccessAndAdminFeatures'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261123103539_AddStudentCourseAccessAndAdminFeatures', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261124042909_InitialcreationOnserver'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261124042909_InitialcreationOnserver', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    IF SCHEMA_ID(N'identity') IS NULL EXEC(N'CREATE SCHEMA [identity];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE TABLE [identity].[AuditLogs] (
        [Id] uniqueidentifier NOT NULL,
        [OrganizationId] uniqueidentifier NULL,
        [ActorUserId] uniqueidentifier NOT NULL,
        [Action] nvarchar(100) NOT NULL,
        [EntityType] nvarchar(100) NOT NULL,
        [EntityId] uniqueidentifier NULL,
        [BeforeJson] nvarchar(max) NULL,
        [AfterJson] nvarchar(max) NULL,
        [IpHash] nvarchar(128) NULL,
        [TraceId] nvarchar(100) NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE TABLE [identity].[Organizations] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        [ExternalReference] nvarchar(100) NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [UpdatedAt] datetime2(3) NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_Organizations] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE TABLE [identity].[Permissions] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(100) NOT NULL,
        [Resource] nvarchar(50) NOT NULL,
        [Action] nvarchar(50) NOT NULL,
        [Description] nvarchar(500) NULL,
        CONSTRAINT [PK_Permissions] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE TABLE [identity].[Roles] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Description] nvarchar(500) NULL,
        [Rank] int NOT NULL,
        [IsSystem] bit NOT NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Roles_Rank_Range] CHECK ([Rank] >= 0 AND [Rank] <= 100)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE TABLE [identity].[AdminUsers] (
        [Id] uniqueidentifier NOT NULL,
        [OrganizationId] uniqueidentifier NULL,
        [Email] nvarchar(320) NOT NULL,
        [DisplayName] nvarchar(200) NOT NULL,
        [PasswordHash] nvarchar(500) NOT NULL,
        [Status] int NOT NULL,
        [MfaEnabled] bit NOT NULL,
        [MustChangePassword] bit NOT NULL,
        [MustEnrollMfa] bit NOT NULL,
        [PermissionVersion] int NOT NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [UpdatedAt] datetime2(3) NULL,
        [DeletedAt] datetime2(3) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_AdminUsers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdminUsers_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [identity].[Organizations] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE TABLE [identity].[Invitations] (
        [Id] uniqueidentifier NOT NULL,
        [OrganizationId] uniqueidentifier NULL,
        [Email] nvarchar(320) NOT NULL,
        [DisplayName] nvarchar(200) NOT NULL,
        [RoleId] uniqueidentifier NOT NULL,
        [ScopeType] int NOT NULL,
        [ScopeId] uniqueidentifier NULL,
        [TokenHash] nvarchar(500) NOT NULL,
        [ExpiresAt] datetime2(3) NOT NULL,
        [UsedAt] datetime2(3) NULL,
        [InvitedBy] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [AcceptedUserId] uniqueidentifier NULL,
        CONSTRAINT [PK_Invitations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Invitations_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [identity].[Organizations] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Invitations_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [identity].[Roles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE TABLE [identity].[RolePermissions] (
        [RoleId] uniqueidentifier NOT NULL,
        [PermissionId] uniqueidentifier NOT NULL,
        [MaxScope] int NOT NULL,
        CONSTRAINT [PK_RolePermissions] PRIMARY KEY ([RoleId], [PermissionId]),
        CONSTRAINT [FK_RolePermissions_Permissions_PermissionId] FOREIGN KEY ([PermissionId]) REFERENCES [identity].[Permissions] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_RolePermissions_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [identity].[Roles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE TABLE [identity].[OrganizationMembers] (
        [Id] uniqueidentifier NOT NULL,
        [OrganizationId] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [JoinedAt] datetime2(3) NOT NULL,
        [RemovedAt] datetime2(3) NULL,
        CONSTRAINT [PK_OrganizationMembers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OrganizationMembers_AdminUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[AdminUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_OrganizationMembers_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [identity].[Organizations] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE TABLE [identity].[RefreshTokens] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [TokenHash] nvarchar(500) NOT NULL,
        [FamilyId] uniqueidentifier NOT NULL,
        [PreviousTokenId] uniqueidentifier NULL,
        [ReplacedByTokenId] uniqueidentifier NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [ExpiresAt] datetime2(3) NOT NULL,
        [RevokedAt] datetime2(3) NULL,
        [RevokedReason] nvarchar(200) NULL,
        [CreatedByIp] nvarchar(64) NULL,
        CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RefreshTokens_AdminUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[AdminUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE TABLE [identity].[UserRoleAssignments] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [RoleId] uniqueidentifier NOT NULL,
        [ScopeType] int NOT NULL,
        [ScopeId] uniqueidentifier NULL,
        [AssignedBy] uniqueidentifier NOT NULL,
        [AssignedAt] datetime2(3) NOT NULL,
        [RevokedAt] datetime2(3) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_UserRoleAssignments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserRoleAssignments_AdminUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[AdminUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserRoleAssignments_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [identity].[Roles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AdminUsers_Email] ON [identity].[AdminUsers] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE INDEX [IX_AdminUsers_OrganizationId] ON [identity].[AdminUsers] ([OrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_ActorUserId] ON [identity].[AuditLogs] ([ActorUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_OrganizationId_CreatedAt] ON [identity].[AuditLogs] ([OrganizationId], [CreatedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE INDEX [IX_Invitations_OrganizationId] ON [identity].[Invitations] ([OrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE INDEX [IX_Invitations_RoleId] ON [identity].[Invitations] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Invitations_TokenHash] ON [identity].[Invitations] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_OrganizationMembers_OrganizationId_UserId] ON [identity].[OrganizationMembers] ([OrganizationId], [UserId]) WHERE [RemovedAt] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE INDEX [IX_OrganizationMembers_UserId] ON [identity].[OrganizationMembers] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Permissions_Code] ON [identity].[Permissions] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE INDEX [IX_RefreshTokens_FamilyId] ON [identity].[RefreshTokens] ([FamilyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RefreshTokens_TokenHash] ON [identity].[RefreshTokens] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE INDEX [IX_RefreshTokens_UserId] ON [identity].[RefreshTokens] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE INDEX [IX_RolePermissions_PermissionId] ON [identity].[RolePermissions] ([PermissionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Roles_Name] ON [identity].[Roles] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    CREATE INDEX [IX_UserRoleAssignments_RoleId] ON [identity].[UserRoleAssignments] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_UserRoleAssignments_UserId_RoleId_ScopeType_ScopeId] ON [identity].[UserRoleAssignments] ([UserId], [RoleId], [ScopeType], [ScopeId]) WHERE [RevokedAt] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125044157_AddRbacFoundation'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261125044157_AddRbacFoundation', N'10.0.15');
END;

COMMIT;
GO

