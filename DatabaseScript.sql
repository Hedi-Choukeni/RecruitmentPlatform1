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
CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [FirstName] nvarchar(max) NOT NULL,
    [LastName] nvarchar(max) NOT NULL,
    [ProfilePicture] nvarchar(max) NULL,
    [Address] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);

CREATE TABLE [Skills] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_Skills] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Candidates] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ProfessionalTitle] nvarchar(max) NULL,
    [Biography] nvarchar(max) NULL,
    [DateOfBirth] datetime2 NULL,
    [Address] nvarchar(max) NULL,
    [City] nvarchar(max) NULL,
    [Country] nvarchar(max) NULL,
    [YearsOfExperience] int NOT NULL,
    [CVFilePath] nvarchar(max) NULL,
    [LinkedInUrl] nvarchar(max) NULL,
    [GitHubUrl] nvarchar(max) NULL,
    CONSTRAINT [PK_Candidates] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Candidates_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Companies] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [CompanyName] nvarchar(150) NOT NULL,
    [Description] nvarchar(max) NULL,
    [Industry] nvarchar(max) NULL,
    [Website] nvarchar(max) NULL,
    [Email] nvarchar(max) NULL,
    [Phone] nvarchar(max) NULL,
    [Address] nvarchar(max) NULL,
    [City] nvarchar(max) NULL,
    [Country] nvarchar(max) NULL,
    [LogoPath] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [IsVerified] bit NOT NULL,
    CONSTRAINT [PK_Companies] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Companies_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Notifications] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [Title] nvarchar(200) NOT NULL,
    [Message] nvarchar(max) NOT NULL,
    [IsRead] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [Type] nvarchar(max) NULL,
    CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Notifications_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [CandidateSkills] (
    [CandidateId] int NOT NULL,
    [SkillId] int NOT NULL,
    CONSTRAINT [PK_CandidateSkills] PRIMARY KEY ([CandidateId], [SkillId]),
    CONSTRAINT [FK_CandidateSkills_Candidates_CandidateId] FOREIGN KEY ([CandidateId]) REFERENCES [Candidates] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_CandidateSkills_Skills_SkillId] FOREIGN KEY ([SkillId]) REFERENCES [Skills] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Educations] (
    [Id] int NOT NULL IDENTITY,
    [CandidateId] int NOT NULL,
    [Institution] nvarchar(200) NOT NULL,
    [Degree] nvarchar(100) NOT NULL,
    [FieldOfStudy] nvarchar(100) NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NULL,
    [Description] nvarchar(max) NULL,
    CONSTRAINT [PK_Educations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Educations_Candidates_CandidateId] FOREIGN KEY ([CandidateId]) REFERENCES [Candidates] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Experiences] (
    [Id] int NOT NULL IDENTITY,
    [CandidateId] int NOT NULL,
    [CompanyName] nvarchar(200) NOT NULL,
    [Position] nvarchar(150) NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NULL,
    [Description] nvarchar(max) NULL,
    [IsCurrent] bit NOT NULL,
    CONSTRAINT [PK_Experiences] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Experiences_Candidates_CandidateId] FOREIGN KEY ([CandidateId]) REFERENCES [Candidates] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [JobOffers] (
    [Id] int NOT NULL IDENTITY,
    [CompanyId] int NOT NULL,
    [Title] nvarchar(200) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Requirements] nvarchar(max) NULL,
    [Responsibilities] nvarchar(max) NULL,
    [Location] nvarchar(max) NOT NULL,
    [ContractType] int NOT NULL,
    [WorkMode] int NOT NULL,
    [SalaryMin] decimal(18,2) NULL,
    [SalaryMax] decimal(18,2) NULL,
    [ExperienceRequired] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ExpirationDate] datetime2 NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_JobOffers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_JobOffers_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Companies] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Applications] (
    [Id] int NOT NULL IDENTITY,
    [JobOfferId] int NOT NULL,
    [CandidateId] int NOT NULL,
    [CoverLetter] nvarchar(max) NULL,
    [CVFilePath] nvarchar(max) NULL,
    [Status] int NOT NULL,
    [AppliedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Applications] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Applications_Candidates_CandidateId] FOREIGN KEY ([CandidateId]) REFERENCES [Candidates] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Applications_JobOffers_JobOfferId] FOREIGN KEY ([JobOfferId]) REFERENCES [JobOffers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [FavoriteJobs] (
    [Id] int NOT NULL IDENTITY,
    [CandidateId] int NOT NULL,
    [JobOfferId] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_FavoriteJobs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FavoriteJobs_Candidates_CandidateId] FOREIGN KEY ([CandidateId]) REFERENCES [Candidates] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_FavoriteJobs_JobOffers_JobOfferId] FOREIGN KEY ([JobOfferId]) REFERENCES [JobOffers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [JobOfferSkills] (
    [JobOfferId] int NOT NULL,
    [SkillId] int NOT NULL,
    CONSTRAINT [PK_JobOfferSkills] PRIMARY KEY ([JobOfferId], [SkillId]),
    CONSTRAINT [FK_JobOfferSkills_JobOffers_JobOfferId] FOREIGN KEY ([JobOfferId]) REFERENCES [JobOffers] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_JobOfferSkills_Skills_SkillId] FOREIGN KEY ([SkillId]) REFERENCES [Skills] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Interviews] (
    [Id] int NOT NULL IDENTITY,
    [ApplicationId] int NOT NULL,
    [InterviewDate] datetime2 NOT NULL,
    [Location] nvarchar(max) NULL,
    [MeetingUrl] nvarchar(max) NULL,
    [Notes] nvarchar(max) NULL,
    [Status] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Interviews] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Interviews_Applications_ApplicationId] FOREIGN KEY ([ApplicationId]) REFERENCES [Applications] ([Id]) ON DELETE CASCADE
);

CREATE UNIQUE INDEX [IX_Applications_CandidateId_JobOfferId] ON [Applications] ([CandidateId], [JobOfferId]);

CREATE INDEX [IX_Applications_JobOfferId] ON [Applications] ([JobOfferId]);

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;

CREATE UNIQUE INDEX [IX_Candidates_UserId] ON [Candidates] ([UserId]);

CREATE INDEX [IX_CandidateSkills_SkillId] ON [CandidateSkills] ([SkillId]);

CREATE UNIQUE INDEX [IX_Companies_UserId] ON [Companies] ([UserId]);

CREATE INDEX [IX_Educations_CandidateId] ON [Educations] ([CandidateId]);

CREATE INDEX [IX_Experiences_CandidateId] ON [Experiences] ([CandidateId]);

CREATE UNIQUE INDEX [IX_FavoriteJobs_CandidateId_JobOfferId] ON [FavoriteJobs] ([CandidateId], [JobOfferId]);

CREATE INDEX [IX_FavoriteJobs_JobOfferId] ON [FavoriteJobs] ([JobOfferId]);

CREATE INDEX [IX_Interviews_ApplicationId] ON [Interviews] ([ApplicationId]);

CREATE INDEX [IX_JobOffers_CompanyId] ON [JobOffers] ([CompanyId]);

CREATE INDEX [IX_JobOfferSkills_SkillId] ON [JobOfferSkills] ([SkillId]);

CREATE INDEX [IX_Notifications_UserId] ON [Notifications] ([UserId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260810182252_InitialCreate', N'9.0.0');

COMMIT;
GO

