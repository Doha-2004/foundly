/* Foundly database - Microsoft SQL Server
   Built from Foundly_ERD_full.pdf. Run this entire file in SSMS.
   Lookup/status values follow the ERD and the website prototype.
*/
IF DB_ID(N'FoundlyDB') IS NULL CREATE DATABASE FoundlyDB;
GO
USE FoundlyDB;
GO

/* Core identity and catalog */
CREATE TABLE dbo.[Role](
 RoleId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Role PRIMARY KEY,
 Name NVARCHAR(20) NOT NULL CONSTRAINT UQ_Role_Name UNIQUE,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Role_CreatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT CK_Role_Name CHECK (Name IN (N'Talent',N'Founder',N'Admin'))
);
CREATE TABLE dbo.[User](
 UserId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_User PRIMARY KEY,
 RoleId INT NOT NULL,
 FullName NVARCHAR(100) NOT NULL,
 Email NVARCHAR(256) NOT NULL CONSTRAINT UQ_User_Email UNIQUE,
 PasswordHash NVARCHAR(256) NULL,
 GoogleId NVARCHAR(100) NULL,
 IsEmailVerified BIT NOT NULL CONSTRAINT DF_User_EmailVerified DEFAULT 0,
 IsActive BIT NOT NULL CONSTRAINT DF_User_IsActive DEFAULT 1,
 FailedLoginCount INT NOT NULL CONSTRAINT DF_User_FailedLogin DEFAULT 0,
 LockoutEnd DATETIME2 NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_User_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_User_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_User_Role FOREIGN KEY(RoleId) REFERENCES dbo.[Role](RoleId),
 CONSTRAINT CK_User_LoginProvider CHECK (PasswordHash IS NOT NULL OR GoogleId IS NOT NULL),
 CONSTRAINT CK_User_FailedLogin CHECK (FailedLoginCount >= 0)
);
CREATE UNIQUE INDEX UX_User_GoogleId_NotNull ON dbo.[User](GoogleId) WHERE GoogleId IS NOT NULL;
CREATE TABLE dbo.Skill(
 SkillId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Skill PRIMARY KEY,
 Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Skill_Name UNIQUE,
 Category NVARCHAR(50) NOT NULL,
 Description NVARCHAR(500) NULL,
 IsActive BIT NOT NULL CONSTRAINT DF_Skill_IsActive DEFAULT 1,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Skill_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Skill_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT CK_Skill_Category CHECK(Category IN (N'Technical',N'Non-technical'))
);
CREATE TABLE dbo.Profile(
 UserId INT NOT NULL CONSTRAINT PK_Profile PRIMARY KEY,
 Bio NVARCHAR(300) NULL,
 PictureUrl NVARCHAR(500) NULL,
 MainRole NVARCHAR(100) NULL,
 ExperienceLevel TINYINT NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Profile_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Profile_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Profile_User FOREIGN KEY(UserId) REFERENCES dbo.[User](UserId) ON DELETE CASCADE,
 CONSTRAINT CK_Profile_Experience CHECK(ExperienceLevel IS NULL OR ExperienceLevel BETWEEN 1 AND 3)
);
CREATE TABLE dbo.Availability(
 AvailabilityId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Availability PRIMARY KEY,
 UserId INT NOT NULL,
 Type TINYINT NOT NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Availability_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Availability_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Availability_User FOREIGN KEY(UserId) REFERENCES dbo.[User](UserId) ON DELETE CASCADE,
 CONSTRAINT UQ_Availability_User UNIQUE(UserId),
 CONSTRAINT CK_Availability_Type CHECK(Type BETWEEN 1 AND 3)
);
CREATE TABLE dbo.UserSkill(
 UserSkillId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_UserSkill PRIMARY KEY,
 UserId INT NOT NULL,
 SkillId INT NOT NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_UserSkill_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_UserSkill_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_UserSkill_User FOREIGN KEY(UserId) REFERENCES dbo.[User](UserId) ON DELETE CASCADE,
 CONSTRAINT FK_UserSkill_Skill FOREIGN KEY(SkillId) REFERENCES dbo.Skill(SkillId),
 CONSTRAINT UQ_UserSkill_User_Skill UNIQUE(UserId,SkillId)
);

/* Assessment setup and question bank */
CREATE TABLE dbo.Assessment(
 AssessmentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Assessment PRIMARY KEY,
 SkillId INT NOT NULL,
 Version INT NOT NULL,
 Title NVARCHAR(150) NOT NULL,
 QuestionCount INT NOT NULL,
 TimeLimitMinutes INT NOT NULL,
 PassScore INT NOT NULL,
 MaxAttempts INT NOT NULL,
 RetakeWaitHours INT NOT NULL,
 ValidityMonths INT NOT NULL,
 RequireFullscreen BIT NOT NULL CONSTRAINT DF_Assessment_Fullscreen DEFAULT 1,
 RequireCamera BIT NOT NULL CONSTRAINT DF_Assessment_Camera DEFAULT 0,
 DetectTabSwitch BIT NOT NULL CONSTRAINT DF_Assessment_TabSwitch DEFAULT 1,
 MaxViolations INT NOT NULL CONSTRAINT DF_Assessment_MaxViolations DEFAULT 3,
 IsActive BIT NOT NULL CONSTRAINT DF_Assessment_IsActive DEFAULT 1,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Assessment_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Assessment_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Assessment_Skill FOREIGN KEY(SkillId) REFERENCES dbo.Skill(SkillId),
 CONSTRAINT UQ_Assessment_Skill_Version UNIQUE(SkillId,Version),
 CONSTRAINT CK_Assessment_Rules CHECK(QuestionCount>0 AND TimeLimitMinutes>0 AND PassScore BETWEEN 0 AND 100 AND MaxAttempts>0 AND RetakeWaitHours>=0 AND ValidityMonths>0 AND MaxViolations>0)
);
CREATE UNIQUE INDEX UX_Assessment_OneActivePerSkill ON dbo.Assessment(SkillId) WHERE IsActive=1;
CREATE TABLE dbo.Question(
 QuestionId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Question PRIMARY KEY,
 SkillId INT NOT NULL,
 Text NVARCHAR(1000) NOT NULL,
 Type TINYINT NOT NULL,
 Difficulty TINYINT NOT NULL,
 IsActive BIT NOT NULL CONSTRAINT DF_Question_IsActive DEFAULT 1,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Question_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Question_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Question_Skill FOREIGN KEY(SkillId) REFERENCES dbo.Skill(SkillId),
 CONSTRAINT CK_Question_Type CHECK(Type BETWEEN 1 AND 5),
 CONSTRAINT CK_Question_Difficulty CHECK(Difficulty BETWEEN 1 AND 3)
);
CREATE TABLE dbo.QuestionOption(
 OptionId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_QuestionOption PRIMARY KEY,
 QuestionId INT NOT NULL,
 Text NVARCHAR(500) NOT NULL,
 IsCorrect BIT NOT NULL CONSTRAINT DF_QuestionOption_IsCorrect DEFAULT 0,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_QuestionOption_CreatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_QuestionOption_Question FOREIGN KEY(QuestionId) REFERENCES dbo.Question(QuestionId) ON DELETE CASCADE
);
CREATE UNIQUE INDEX UX_QuestionOption_OneCorrect ON dbo.QuestionOption(QuestionId) WHERE IsCorrect=1;
CREATE TABLE dbo.AssessmentQuestion(
 AssessmentId INT NOT NULL,
 QuestionId INT NOT NULL,
 MinScore INT NOT NULL,
 MaxScore INT NOT NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_AssessmentQuestion_CreatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT PK_AssessmentQuestion PRIMARY KEY(AssessmentId,QuestionId),
 CONSTRAINT FK_AssessmentQuestion_Assessment FOREIGN KEY(AssessmentId) REFERENCES dbo.Assessment(AssessmentId) ON DELETE CASCADE,
 CONSTRAINT FK_AssessmentQuestion_Question FOREIGN KEY(QuestionId) REFERENCES dbo.Question(QuestionId),
 CONSTRAINT CK_AssessmentQuestion_Score CHECK(MinScore>=0 AND MaxScore>=MinScore)
);
CREATE TABLE dbo.ValidationLevel(
 ValidationLevelId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ValidationLevel PRIMARY KEY,
 Name NVARCHAR(30) NOT NULL CONSTRAINT UQ_ValidationLevel_Name UNIQUE,
 MinScore INT NOT NULL,
 MaxScore INT NOT NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ValidationLevel_CreatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT CK_ValidationLevel_Score CHECK(MinScore BETWEEN 0 AND 100 AND MaxScore BETWEEN MinScore AND 100)
);

/* Projects, positions, and team lifecycle */
CREATE TABLE dbo.Project(
 ProjectId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Project PRIMARY KEY,
 OwnerId INT NOT NULL,
 Title NVARCHAR(100) NOT NULL,
 PublicSummary NVARCHAR(500) NOT NULL,
 PrivateDetails NVARCHAR(4000) NULL,
 TeamSize INT NOT NULL,
 Status TINYINT NOT NULL CONSTRAINT DF_Project_Status DEFAULT 1,
 PublishedAt DATETIME2 NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Project_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Project_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Project_Owner FOREIGN KEY(OwnerId) REFERENCES dbo.[User](UserId),
 CONSTRAINT CK_Project_TeamSize CHECK(TeamSize BETWEEN 2 AND 20),
 CONSTRAINT CK_Project_Status CHECK(Status BETWEEN 1 AND 4)
);
CREATE TABLE dbo.ProjectPosition(
 PositionId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProjectPosition PRIMARY KEY,
 ProjectId INT NOT NULL,
 Title NVARCHAR(100) NOT NULL,
 MinExperience TINYINT NOT NULL,
 RequiredAvailability TINYINT NOT NULL CONSTRAINT DF_Position_Availability DEFAULT 1,
 Openings INT NOT NULL,
 FilledCount INT NOT NULL CONSTRAINT DF_Position_Filled DEFAULT 0,
 IsActive BIT NOT NULL CONSTRAINT DF_Position_IsActive DEFAULT 1,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Position_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Position_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Position_Project FOREIGN KEY(ProjectId) REFERENCES dbo.Project(ProjectId) ON DELETE CASCADE,
 CONSTRAINT CK_Position_Experience CHECK(MinExperience BETWEEN 1 AND 3),
 CONSTRAINT CK_Position_Availability CHECK(RequiredAvailability BETWEEN 1 AND 3),
 CONSTRAINT CK_Position_Openings CHECK(Openings>0 AND FilledCount BETWEEN 0 AND Openings)
);
CREATE TABLE dbo.PositionSkill(
 PositionId INT NOT NULL,
 SkillId INT NOT NULL,
 MinScore INT NOT NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_PositionSkill_CreatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT PK_PositionSkill PRIMARY KEY(PositionId,SkillId),
 CONSTRAINT FK_PositionSkill_Position FOREIGN KEY(PositionId) REFERENCES dbo.ProjectPosition(PositionId) ON DELETE CASCADE,
 CONSTRAINT FK_PositionSkill_Skill FOREIGN KEY(SkillId) REFERENCES dbo.Skill(SkillId),
 CONSTRAINT CK_PositionSkill_MinScore CHECK(MinScore BETWEEN 0 AND 100)
);
CREATE TABLE dbo.Team(
 TeamId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Team PRIMARY KEY,
 ProjectId INT NOT NULL CONSTRAINT UQ_Team_Project UNIQUE,
 FormedBy INT NOT NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Team_CreatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Team_Project FOREIGN KEY(ProjectId) REFERENCES dbo.Project(ProjectId),
 CONSTRAINT FK_Team_FormedBy FOREIGN KEY(FormedBy) REFERENCES dbo.[User](UserId)
);
CREATE TABLE dbo.TeamMember(
 TeamMemberId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TeamMember PRIMARY KEY,
 TeamId INT NOT NULL,
 UserId INT NOT NULL,
 PositionId INT NULL,
 Source TINYINT NOT NULL,
 JoinedAt DATETIME2 NOT NULL CONSTRAINT DF_TeamMember_JoinedAt DEFAULT SYSUTCDATETIME(),
 LeftAt DATETIME2 NULL,
 CONSTRAINT FK_TeamMember_Team FOREIGN KEY(TeamId) REFERENCES dbo.Team(TeamId) ON DELETE CASCADE,
 CONSTRAINT FK_TeamMember_User FOREIGN KEY(UserId) REFERENCES dbo.[User](UserId),
 CONSTRAINT FK_TeamMember_Position FOREIGN KEY(PositionId) REFERENCES dbo.ProjectPosition(PositionId),
 CONSTRAINT UQ_TeamMember_Team_User UNIQUE(TeamId,UserId),
 CONSTRAINT CK_TeamMember_Source CHECK(Source BETWEEN 1 AND 3)
);

/* Applications and invitations */
CREATE TABLE dbo.Application(
 ApplicationId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Application PRIMARY KEY,
 PositionId INT NOT NULL,
 TalentId INT NOT NULL,
 FounderId INT NOT NULL,
 Message NVARCHAR(500) NULL,
 Status TINYINT NOT NULL CONSTRAINT DF_Application_Status DEFAULT 1,
 DecidedAt DATETIME2 NULL,
 DecisionReason NVARCHAR(300) NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Application_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Application_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Application_Position FOREIGN KEY(PositionId) REFERENCES dbo.ProjectPosition(PositionId),
 CONSTRAINT FK_Application_Talent FOREIGN KEY(TalentId) REFERENCES dbo.[User](UserId),
 CONSTRAINT FK_Application_Founder FOREIGN KEY(FounderId) REFERENCES dbo.[User](UserId),
 CONSTRAINT UQ_Application_Position_Talent UNIQUE(PositionId,TalentId),
 CONSTRAINT CK_Application_Status CHECK(Status BETWEEN 1 AND 5)
);
CREATE TABLE dbo.Invitation(
 InvitationId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Invitation PRIMARY KEY,
 PositionId INT NOT NULL,
 TalentId INT NOT NULL,
 FounderId INT NOT NULL,
 Message NVARCHAR(500) NULL,
 Status TINYINT NOT NULL CONSTRAINT DF_Invitation_Status DEFAULT 1,
 ExpiresAt DATETIME2 NOT NULL,
 RespondedAt DATETIME2 NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Invitation_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Invitation_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Invitation_Position FOREIGN KEY(PositionId) REFERENCES dbo.ProjectPosition(PositionId),
 CONSTRAINT FK_Invitation_Talent FOREIGN KEY(TalentId) REFERENCES dbo.[User](UserId),
 CONSTRAINT FK_Invitation_Founder FOREIGN KEY(FounderId) REFERENCES dbo.[User](UserId),
 CONSTRAINT CK_Invitation_Status CHECK(Status BETWEEN 1 AND 5)
);

/* Assessment attempts, violations, answers, and validations */
CREATE TABLE dbo.AssessmentAttempt(
 AttemptId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AssessmentAttempt PRIMARY KEY,
 UserId INT NOT NULL,
 AssessmentId INT NOT NULL,
 StartedAt DATETIME2 NOT NULL CONSTRAINT DF_Attempt_StartedAt DEFAULT SYSUTCDATETIME(),
 DeadlineAt DATETIME2 NOT NULL,
 SubmittedAt DATETIME2 NULL,
 Status TINYINT NOT NULL CONSTRAINT DF_Attempt_Status DEFAULT 1,
 Score INT NULL,
 Passed BIT NULL,
 ViolationCount INT NOT NULL CONSTRAINT DF_Attempt_Violations DEFAULT 0,
 ReviewedBy INT NULL,
 ReviewedAt DATETIME2 NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Attempt_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Attempt_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Attempt_User FOREIGN KEY(UserId) REFERENCES dbo.[User](UserId),
 CONSTRAINT FK_Attempt_Assessment FOREIGN KEY(AssessmentId) REFERENCES dbo.Assessment(AssessmentId),
 CONSTRAINT FK_Attempt_Reviewer FOREIGN KEY(ReviewedBy) REFERENCES dbo.[User](UserId),
 CONSTRAINT CK_Attempt_Status CHECK(Status BETWEEN 1 AND 5),
 CONSTRAINT CK_Attempt_Score CHECK(Score IS NULL OR Score BETWEEN 0 AND 100),
 CONSTRAINT CK_Attempt_Violations CHECK(ViolationCount>=0)
);
CREATE TABLE dbo.AttemptViolation(
 ViolationId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AttemptViolation PRIMARY KEY,
 AttemptId INT NOT NULL,
 Type TINYINT NOT NULL,
 OccurredAt DATETIME2 NOT NULL CONSTRAINT DF_Violation_OccurredAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Violation_Attempt FOREIGN KEY(AttemptId) REFERENCES dbo.AssessmentAttempt(AttemptId) ON DELETE CASCADE,
 CONSTRAINT CK_Violation_Type CHECK(Type BETWEEN 1 AND 4)
);
CREATE TABLE dbo.AssessmentAnswer(
 AnswerId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AssessmentAnswer PRIMARY KEY,
 AttemptId INT NOT NULL,
 QuestionId INT NOT NULL,
 SelectedOptionId INT NULL,
 DisplayOrder INT NOT NULL,
 IsCorrect BIT NULL,
 AnsweredAt DATETIME2 NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Answer_CreatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Answer_Attempt FOREIGN KEY(AttemptId) REFERENCES dbo.AssessmentAttempt(AttemptId) ON DELETE CASCADE,
 CONSTRAINT FK_Answer_Question FOREIGN KEY(QuestionId) REFERENCES dbo.Question(QuestionId),
 CONSTRAINT UQ_Answer_Attempt_Question UNIQUE(AttemptId,QuestionId),
 CONSTRAINT UQ_Answer_Id_Option UNIQUE(AnswerId,SelectedOptionId),
 CONSTRAINT CK_Answer_DisplayOrder CHECK(DisplayOrder>0)
);
CREATE TABLE dbo.AssessmentAnswerOption(
 AnswerId INT NOT NULL,
 OptionId INT NOT NULL,
 CONSTRAINT PK_AssessmentAnswerOption PRIMARY KEY(AnswerId,OptionId),
 CONSTRAINT FK_AnswerOption_Answer FOREIGN KEY(AnswerId) REFERENCES dbo.AssessmentAnswer(AnswerId) ON DELETE CASCADE,
 CONSTRAINT FK_AnswerOption_Option FOREIGN KEY(OptionId) REFERENCES dbo.QuestionOption(OptionId)
);
ALTER TABLE dbo.AssessmentAnswer ADD CONSTRAINT FK_Answer_SelectedOption FOREIGN KEY(AnswerId,SelectedOptionId) REFERENCES dbo.AssessmentAnswerOption(AnswerId,OptionId);
CREATE TABLE dbo.SkillValidation(
 ValidationId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SkillValidation PRIMARY KEY,
 UserId INT NOT NULL,
 SkillId INT NOT NULL,
 AttemptId INT NOT NULL,
 Score INT NOT NULL,
 ValidationLevelId INT NOT NULL,
 ValidatedAt DATETIME2 NOT NULL,
 ExpiresAt DATETIME2 NOT NULL,
 Status TINYINT NOT NULL CONSTRAINT DF_Validation_Status DEFAULT 1,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Validation_CreatedAt DEFAULT SYSUTCDATETIME(),
 UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Validation_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Validation_User FOREIGN KEY(UserId) REFERENCES dbo.[User](UserId),
 CONSTRAINT FK_Validation_Skill FOREIGN KEY(SkillId) REFERENCES dbo.Skill(SkillId),
 CONSTRAINT FK_Validation_Attempt FOREIGN KEY(AttemptId) REFERENCES dbo.AssessmentAttempt(AttemptId),
 CONSTRAINT FK_Validation_Level FOREIGN KEY(ValidationLevelId) REFERENCES dbo.ValidationLevel(ValidationLevelId),
 CONSTRAINT UQ_Validation_Attempt UNIQUE(AttemptId),
 CONSTRAINT CK_Validation_Score CHECK(Score BETWEEN 0 AND 100),
 CONSTRAINT CK_Validation_Status CHECK(Status BETWEEN 1 AND 3),
 CONSTRAINT CK_Validation_Dates CHECK(ExpiresAt>ValidatedAt)
);

/* Conversations and messaging */
CREATE TABLE dbo.Conversation(
 ConversationId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Conversation PRIMARY KEY,
 TeamId INT NOT NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Conversation_CreatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Conversation_Team FOREIGN KEY(TeamId) REFERENCES dbo.Team(TeamId) ON DELETE CASCADE,
 CONSTRAINT UQ_Conversation_Team UNIQUE(TeamId)
);
CREATE TABLE dbo.ConversationMember(
 ConversationId INT NOT NULL,
 UserId INT NOT NULL,
 JoinedAt DATETIME2 NOT NULL CONSTRAINT DF_ConversationMember_JoinedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT PK_ConversationMember PRIMARY KEY(ConversationId,UserId),
 CONSTRAINT FK_ConversationMember_Conversation FOREIGN KEY(ConversationId) REFERENCES dbo.Conversation(ConversationId) ON DELETE CASCADE,
 CONSTRAINT FK_ConversationMember_User FOREIGN KEY(UserId) REFERENCES dbo.[User](UserId)
);
CREATE TABLE dbo.Message(
 MessageId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Message PRIMARY KEY,
 ConversationId INT NOT NULL,
 SenderId INT NOT NULL,
 Text NVARCHAR(1000) NOT NULL,
 SentAt DATETIME2 NOT NULL CONSTRAINT DF_Message_SentAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Message_Conversation FOREIGN KEY(ConversationId) REFERENCES dbo.Conversation(ConversationId) ON DELETE CASCADE,
 CONSTRAINT FK_Message_Sender FOREIGN KEY(SenderId) REFERENCES dbo.[User](UserId)
);

/* Notifications, tokens, settings, and audit trail */
CREATE TABLE dbo.Notification(
 NotificationId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Notification PRIMARY KEY,
 UserId INT NOT NULL,
 Type TINYINT NOT NULL,
 Title NVARCHAR(100) NOT NULL,
 Body NVARCHAR(500) NOT NULL,
 RelatedEntityType NVARCHAR(50) NULL,
 RelatedEntityId INT NULL,
 IsRead BIT NOT NULL CONSTRAINT DF_Notification_IsRead DEFAULT 0,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Notification_CreatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_Notification_User FOREIGN KEY(UserId) REFERENCES dbo.[User](UserId) ON DELETE CASCADE,
 CONSTRAINT CK_Notification_Type CHECK(Type BETWEEN 1 AND 5)
);
CREATE TABLE dbo.RefreshToken(
 RefreshTokenId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_RefreshToken PRIMARY KEY,
 UserId INT NOT NULL,
 TokenHash NVARCHAR(256) NOT NULL CONSTRAINT UQ_RefreshToken_Hash UNIQUE,
 ExpiresAt DATETIME2 NOT NULL,
 RevokedAt DATETIME2 NULL,
 ReplacedByTokenId INT NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_RefreshToken_CreatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_RefreshToken_User FOREIGN KEY(UserId) REFERENCES dbo.[User](UserId) ON DELETE CASCADE,
 CONSTRAINT FK_RefreshToken_ReplacedBy FOREIGN KEY(ReplacedByTokenId) REFERENCES dbo.RefreshToken(RefreshTokenId)
);
CREATE TABLE dbo.EmailVerificationToken(
 TokenId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EmailVerificationToken PRIMARY KEY,
 UserId INT NOT NULL,
 TokenHash NVARCHAR(256) NOT NULL CONSTRAINT UQ_EmailToken_Hash UNIQUE,
 ExpiresAt DATETIME2 NOT NULL,
 UsedAt DATETIME2 NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_EmailToken_CreatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_EmailToken_User FOREIGN KEY(UserId) REFERENCES dbo.[User](UserId) ON DELETE CASCADE
);
CREATE TABLE dbo.SystemSetting(
 SettingKey NVARCHAR(100) NOT NULL CONSTRAINT PK_SystemSetting PRIMARY KEY,
 Value NVARCHAR(500) NOT NULL,
 UpdatedBy INT NULL,
 UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_SystemSetting_UpdatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_SystemSetting_UpdatedBy FOREIGN KEY(UpdatedBy) REFERENCES dbo.[User](UserId)
);
CREATE TABLE dbo.AuditLog(
 AuditLogId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AuditLog PRIMARY KEY,
 UserId INT NULL,
 Action NVARCHAR(100) NOT NULL,
 EntityType NVARCHAR(50) NULL,
 EntityId INT NULL,
 Details NVARCHAR(2000) NULL,
 IpAddress NVARCHAR(45) NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_AuditLog_CreatedAt DEFAULT SYSUTCDATETIME(),
 CONSTRAINT FK_AuditLog_User FOREIGN KEY(UserId) REFERENCES dbo.[User](UserId)
);
GO

/* Useful indexes for common lookup and matching operations */
CREATE INDEX IX_Project_Owner_Status ON dbo.Project(OwnerId,Status);
CREATE INDEX IX_ProjectPosition_Project_Active ON dbo.ProjectPosition(ProjectId,IsActive);
CREATE INDEX IX_Application_Talent_Status ON dbo.Application(TalentId,Status);
CREATE INDEX IX_Application_Position_Status ON dbo.Application(PositionId,Status);
CREATE INDEX IX_Invitation_Talent_Status_Expiry ON dbo.Invitation(TalentId,Status,ExpiresAt);
CREATE INDEX IX_Attempt_User_Assessment_Started ON dbo.AssessmentAttempt(UserId,AssessmentId,StartedAt DESC);
CREATE INDEX IX_Validation_User_Skill_Status_Expiry ON dbo.SkillValidation(UserId,SkillId,Status,ExpiresAt);
CREATE INDEX IX_Notification_User_Read_Created ON dbo.Notification(UserId,IsRead,CreatedAt DESC);
CREATE INDEX IX_Message_Conversation_Sent ON dbo.Message(ConversationId,SentAt);
CREATE INDEX IX_AuditLog_CreatedAt ON dbo.AuditLog(CreatedAt DESC);
GO

/* Seed lookup values from the ERD / prototype. */
INSERT INTO dbo.[Role](Name) VALUES (N'Talent'),(N'Founder'),(N'Admin');
INSERT INTO dbo.ValidationLevel(Name,MinScore,MaxScore) VALUES
 (N'Basic',60,69),(N'Intermediate',70,84),(N'Advanced',85,100);
INSERT INTO dbo.SystemSetting(SettingKey,Value) VALUES
 (N'MatchWeightSkills',N'40'),(N'MatchWeightValidation',N'30'),
 (N'MatchWeightExperience',N'20'),(N'MatchWeightAvailability',N'10'),
 (N'InvitationExpiryDays',N'7'),(N'ValidationReminderDays',N'30'),
 (N'MinimumAssessmentPassScore',N'60');
GO

/* Quick verification */
SELECT s.name AS SchemaName, t.name AS TableName
FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id
WHERE s.name=N'dbo' ORDER BY t.name;
GO
