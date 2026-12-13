/* SLARAMS complete SQL Server schema. Run against SubjectLoadingDB. */
IF DB_ID(N'SubjectLoadingDB') IS NULL CREATE DATABASE SubjectLoadingDB;
GO
USE SubjectLoadingDB;
GO

IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Roles
	(
		RoleId INT NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
		RoleName NVARCHAR(30) NOT NULL CONSTRAINT UQ_Roles_RoleName UNIQUE
	);
	INSERT dbo.Roles (RoleId, RoleName) VALUES (1, N'Admin'), (2, N'Registrar'), (3, N'Faculty');
END;
GO

IF OBJECT_ID(N'dbo.Departments', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Departments
	(
		DepartmentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Departments PRIMARY KEY,
		Code NVARCHAR(20) NOT NULL CONSTRAINT UQ_Departments_Code UNIQUE,
		Name NVARCHAR(120) NOT NULL CONSTRAINT UQ_Departments_Name UNIQUE
	);
END;
GO

IF OBJECT_ID(N'dbo.Programs', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Programs
	(
		ProgramId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Programs PRIMARY KEY,
		DepartmentId INT NOT NULL,
		Code NVARCHAR(20) NOT NULL CONSTRAINT UQ_Programs_Code UNIQUE,
		Name NVARCHAR(120) NOT NULL,
		IsActive BIT NOT NULL CONSTRAINT DF_Programs_IsActive DEFAULT 1,
		CONSTRAINT FK_Programs_Departments FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments(DepartmentId)
	);
END;
GO

IF OBJECT_ID(N'dbo.Majors', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Majors
	(
		MajorId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Majors PRIMARY KEY,
		ProgramId INT NOT NULL,
		Code NVARCHAR(20) NOT NULL CONSTRAINT UQ_Majors_Code UNIQUE,
		Name NVARCHAR(120) NOT NULL,
		IsActive BIT NOT NULL CONSTRAINT DF_Majors_IsActive DEFAULT 1,
		CONSTRAINT FK_Majors_Programs FOREIGN KEY (ProgramId) REFERENCES dbo.Programs(ProgramId)
	);
END;
GO

IF OBJECT_ID(N'dbo.AcademicSections', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.AcademicSections
	(
		SectionId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AcademicSections PRIMARY KEY,
		SectionCode NVARCHAR(40) NOT NULL CONSTRAINT UQ_AcademicSections_SectionCode UNIQUE,
		ProgramCode NVARCHAR(20) NOT NULL,
		ProgramName NVARCHAR(120) NOT NULL,
		YearLevel NVARCHAR(30) NOT NULL,
		MaxCapacity INT NOT NULL,
		IsActive BIT NOT NULL CONSTRAINT DF_AcademicSections_IsActive DEFAULT 1,
		CONSTRAINT CK_AcademicSections_MaxCapacity CHECK (MaxCapacity > 0)
	);
END;
GO

IF OBJECT_ID(N'dbo.AcademicTerms', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.AcademicTerms
	(
		AcademicTermId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AcademicTerms PRIMARY KEY,
		Name NVARCHAR(80) NOT NULL CONSTRAINT UQ_AcademicTerms_Name UNIQUE,
		StartDate DATE NOT NULL,
		EndDate DATE NOT NULL,
		IsCurrent BIT NOT NULL CONSTRAINT DF_AcademicTerms_IsCurrent DEFAULT 0,
		CONSTRAINT CK_AcademicTerms_Dates CHECK (EndDate >= StartDate)
	);
END;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Users
	(
		UserId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
		Username NVARCHAR(50) NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
		PasswordHash NVARCHAR(500) NOT NULL,
		FullName NVARCHAR(150) NOT NULL,
		Email NVARCHAR(150) NOT NULL,
		RoleId INT NOT NULL,
		DepartmentId INT NULL,
		Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Users_Status DEFAULT N'Active',
		FailedAttempts INT NOT NULL CONSTRAINT DF_Users_FailedAttempts DEFAULT 0,
		LastLogin DATETIME NULL,
		CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId),
		CONSTRAINT FK_Users_Departments FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments(DepartmentId),
		CONSTRAINT CK_Users_Status CHECK (Status IN (N'Active', N'Inactive', N'Locked'))
	);
END;
GO

IF OBJECT_ID(N'dbo.AuditLogs', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.AuditLogs
	(
		AuditLogId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AuditLogs PRIMARY KEY,
		ActorUserId INT NULL,
		Actor NVARCHAR(150) NOT NULL,
		Module NVARCHAR(80) NOT NULL,
		Details NVARCHAR(1000) NOT NULL,
		Outcome NVARCHAR(30) NOT NULL,
		LoggedAt DATETIME NOT NULL CONSTRAINT DF_AuditLogs_LoggedAt DEFAULT GETDATE()
	);
END;
GO

IF OBJECT_ID(N'dbo.Subjects', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Subjects
	(
		SubjectId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Subjects PRIMARY KEY,
		Code NVARCHAR(30) NOT NULL CONSTRAINT UQ_Subjects_Code UNIQUE,
		Title NVARCHAR(150) NOT NULL,
		Units INT NOT NULL CONSTRAINT DF_Subjects_Units DEFAULT 0,
		LectureHours DECIMAL(5,2) NOT NULL CONSTRAINT DF_Subjects_LectureHours DEFAULT 0,
		LabHours DECIMAL(5,2) NOT NULL CONSTRAINT DF_Subjects_LabHours DEFAULT 0,
		DepartmentId INT NULL,
		YearLevel NVARCHAR(30) NULL,
		PrerequisiteId INT NULL,
		RequiresLab BIT NOT NULL CONSTRAINT DF_Subjects_RequiresLab DEFAULT 0,
		ActiveThisTerm BIT NOT NULL CONSTRAINT DF_Subjects_ActiveThisTerm DEFAULT 1,
		Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Subjects_Status DEFAULT N'Active',
		CONSTRAINT FK_Subjects_Departments FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments(DepartmentId),
		CONSTRAINT FK_Subjects_Prerequisite FOREIGN KEY (PrerequisiteId) REFERENCES dbo.Subjects(SubjectId),
		CONSTRAINT CK_Subjects_Units CHECK (Units >= 0),
		CONSTRAINT CK_Subjects_Hours CHECK (LectureHours >= 0 AND LabHours >= 0)
	);
END;
GO

IF OBJECT_ID(N'dbo.Rooms', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Rooms
	(
		RoomId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Rooms PRIMARY KEY,
		Name NVARCHAR(50) NOT NULL CONSTRAINT UQ_Rooms_Name UNIQUE,
		Building NVARCHAR(100) NOT NULL CONSTRAINT DF_Rooms_Building DEFAULT N'',
		Capacity INT NOT NULL CONSTRAINT DF_Rooms_Capacity DEFAULT 0,
		RoomType NVARCHAR(50) NOT NULL CONSTRAINT DF_Rooms_RoomType DEFAULT N'General',
		IsActive BIT NOT NULL CONSTRAINT DF_Rooms_IsActive DEFAULT 1,
		CONSTRAINT CK_Rooms_Capacity CHECK (Capacity >= 0)
	);
END;
GO

IF OBJECT_ID(N'dbo.FacultyLoadLimits', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.FacultyLoadLimits
	(
		FacultyId INT NOT NULL CONSTRAINT PK_FacultyLoadLimits PRIMARY KEY,
		MaxUnits INT NOT NULL,
		OverloadApproved BIT NOT NULL CONSTRAINT DF_FacultyLoadLimits_OverloadApproved DEFAULT 0,
		CONSTRAINT FK_FacultyLoadLimits_Users FOREIGN KEY (FacultyId) REFERENCES dbo.Users(UserId),
		CONSTRAINT CK_FacultyLoadLimits_MaxUnits CHECK (MaxUnits > 0)
	);
END;
GO

IF OBJECT_ID(N'dbo.Schedules', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Schedules
	(
		ScheduleId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Schedules PRIMARY KEY,
		SubjectId INT NOT NULL,
		FacultyId INT NOT NULL,
		AcademicTermId INT NULL,
		Section NVARCHAR(50) NOT NULL,
		Days NVARCHAR(100) NOT NULL,
		StartTime TIME NOT NULL,
		EndTime TIME NOT NULL,
		Room NVARCHAR(50) NOT NULL,
		ExpectedEnrollment INT NOT NULL CONSTRAINT DF_Schedules_ExpectedEnrollment DEFAULT 0,
		Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Schedules_Status DEFAULT N'Draft',
		CONSTRAINT FK_Schedules_Subjects FOREIGN KEY (SubjectId) REFERENCES dbo.Subjects(SubjectId),
		CONSTRAINT FK_Schedules_Faculty FOREIGN KEY (FacultyId) REFERENCES dbo.Users(UserId),
		CONSTRAINT FK_Schedules_AcademicTerms FOREIGN KEY (AcademicTermId) REFERENCES dbo.AcademicTerms(AcademicTermId),
		CONSTRAINT CK_Schedules_TimeRange CHECK (EndTime > StartTime),
		CONSTRAINT CK_Schedules_Enrollment CHECK (ExpectedEnrollment >= 0)
	);
END;
GO

IF OBJECT_ID(N'dbo.SubjectOfferings', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.SubjectOfferings
	(
		SubjectOfferingId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SubjectOfferings PRIMARY KEY,
		SubjectId INT NOT NULL,
		AcademicTermId INT NOT NULL,
		ProgramId INT NOT NULL,
		YearLevel NVARCHAR(30) NOT NULL,
		Sections NVARCHAR(400) NOT NULL CONSTRAINT DF_SubjectOfferings_Sections DEFAULT N'',
		Status NVARCHAR(20) NOT NULL CONSTRAINT DF_SubjectOfferings_Status DEFAULT N'Active',
		CONSTRAINT FK_SubjectOfferings_Subjects FOREIGN KEY (SubjectId) REFERENCES dbo.Subjects(SubjectId),
		CONSTRAINT FK_SubjectOfferings_AcademicTerms FOREIGN KEY (AcademicTermId) REFERENCES dbo.AcademicTerms(AcademicTermId),
		CONSTRAINT FK_SubjectOfferings_Programs FOREIGN KEY (ProgramId) REFERENCES dbo.Programs(ProgramId)
	);
END;
GO

IF OBJECT_ID(N'dbo.ScheduleChangeRequests', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.ScheduleChangeRequests
	(
		RequestId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ScheduleChangeRequests PRIMARY KEY,
		ScheduleId INT NOT NULL,
		FacultyId INT NOT NULL,
		ChangeType NVARCHAR(40) NOT NULL,
		ProposedDays NVARCHAR(100) NOT NULL,
		ProposedStartTime TIME NOT NULL,
		ProposedEndTime TIME NOT NULL,
		ProposedRoom NVARCHAR(50) NOT NULL,
		Reason NVARCHAR(1000) NOT NULL,
		Status NVARCHAR(20) NOT NULL CONSTRAINT DF_ScheduleChangeRequests_Status DEFAULT N'Pending',
		SubmittedAt DATETIME NOT NULL CONSTRAINT DF_ScheduleChangeRequests_SubmittedAt DEFAULT GETDATE(),
		ReviewedAt DATETIME NULL,
		CONSTRAINT FK_ChangeRequests_Schedules FOREIGN KEY (ScheduleId) REFERENCES dbo.Schedules(ScheduleId),
		CONSTRAINT FK_ChangeRequests_Faculty FOREIGN KEY (FacultyId) REFERENCES dbo.Users(UserId)
	);
END;
GO

IF OBJECT_ID(N'dbo.ApplicationSettings', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.ApplicationSettings
	(
		SettingKey NVARCHAR(100) NOT NULL CONSTRAINT PK_ApplicationSettings PRIMARY KEY,
		SettingValue NVARCHAR(4000) NOT NULL
	);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Schedules_FacultyTime' AND object_id = OBJECT_ID(N'dbo.Schedules'))
	CREATE INDEX IX_Schedules_FacultyTime ON dbo.Schedules(FacultyId, Days, StartTime, EndTime);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Schedules_RoomTime' AND object_id = OBJECT_ID(N'dbo.Schedules'))
	CREATE INDEX IX_Schedules_RoomTime ON dbo.Schedules(Room, Days, StartTime, EndTime);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Schedules_Term' AND object_id = OBJECT_ID(N'dbo.Schedules'))
	CREATE INDEX IX_Schedules_Term ON dbo.Schedules(AcademicTermId, Status);
GO
