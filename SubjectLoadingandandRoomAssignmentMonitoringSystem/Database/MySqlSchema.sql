-- MySQL 8.0.16+ / MySQL Workbench. Safe to rerun; existing records are retained.
CREATE DATABASE IF NOT EXISTS SubjectLoadingDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE SubjectLoadingDB;

-- schema-tables
CREATE TABLE IF NOT EXISTS Roles (
		RoleId INT NOT NULL PRIMARY KEY,
		RoleName VARCHAR(30) NOT NULL UNIQUE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS Departments (
		DepartmentId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
		Code VARCHAR(20) NOT NULL UNIQUE,
		Name VARCHAR(120) NOT NULL UNIQUE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS Programs (
		ProgramId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
		DepartmentId INT NOT NULL,
		Code VARCHAR(20) NOT NULL UNIQUE,
		Name VARCHAR(120) NOT NULL,
		IsActive BOOLEAN NOT NULL DEFAULT 1,
		CONSTRAINT FK_Programs_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS Majors (
		MajorId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
		ProgramId INT NOT NULL,
		Code VARCHAR(20) NOT NULL UNIQUE,
		Name VARCHAR(120) NOT NULL,
		IsActive BOOLEAN NOT NULL DEFAULT 1,
		CONSTRAINT FK_Majors_Programs FOREIGN KEY (ProgramId) REFERENCES Programs(ProgramId)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS AcademicSections (
		SectionId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
		SectionCode VARCHAR(40) NOT NULL UNIQUE,
		ProgramCode VARCHAR(20) NOT NULL,
		ProgramName VARCHAR(120) NOT NULL,
		YearLevel VARCHAR(30) NOT NULL,
		MaxCapacity INT NOT NULL,
		IsActive BOOLEAN NOT NULL DEFAULT 1,
		CONSTRAINT CK_AcademicSections_MaxCapacity CHECK (MaxCapacity > 0)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS AcademicTerms (
		AcademicTermId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
		Name VARCHAR(80) NOT NULL UNIQUE,
		StartDate DATE NOT NULL,
		EndDate DATE NOT NULL,
		IsCurrent BOOLEAN NOT NULL DEFAULT 0,
		CONSTRAINT CK_AcademicTerms_Dates CHECK (EndDate >= StartDate)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS Users (
		UserId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
		Username VARCHAR(50) NOT NULL UNIQUE,
		PasswordHash VARCHAR(500) NOT NULL,
		first_name VARCHAR(75) NOT NULL,
		middle_name VARCHAR(75) NOT NULL DEFAULT '',
		last_name VARCHAR(75) NOT NULL,
		Email VARCHAR(150) NOT NULL UNIQUE,
		RoleId INT NOT NULL,
		DepartmentId INT NULL,
		Status VARCHAR(20) NOT NULL DEFAULT 'Active',
		FailedAttempts INT NOT NULL DEFAULT 0,
		LastLogin DATETIME NULL,
		CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId),
		CONSTRAINT FK_Users_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId),
		CONSTRAINT CK_Users_Status CHECK (Status IN ('Active', 'Inactive', 'Locked'))
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS AuditLogs (
		AuditLogId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
		ActorUserId INT NULL,
		Actor VARCHAR(150) NOT NULL,
		Module VARCHAR(80) NOT NULL,
		Details VARCHAR(1000) NOT NULL,
		Outcome VARCHAR(30) NOT NULL,
		LoggedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS Subjects (
		SubjectId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
		Code VARCHAR(30) NOT NULL UNIQUE,
		Title VARCHAR(150) NOT NULL,
		Units INT NOT NULL DEFAULT 0,
		LectureHours DECIMAL(5,2) NOT NULL DEFAULT 0,
		LabHours DECIMAL(5,2) NOT NULL DEFAULT 0,
		DepartmentId INT NULL,
		YearLevel VARCHAR(30) NULL,
		PrerequisiteId INT NULL,
		RequiresLab BOOLEAN NOT NULL DEFAULT 0,
		ActiveThisTerm BOOLEAN NOT NULL DEFAULT 1,
		Status VARCHAR(20) NOT NULL DEFAULT 'Active',
		CONSTRAINT FK_Subjects_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId),
		CONSTRAINT FK_Subjects_Prerequisite FOREIGN KEY (PrerequisiteId) REFERENCES Subjects(SubjectId),
		CONSTRAINT CK_Subjects_Units CHECK (Units >= 0),
		CONSTRAINT CK_Subjects_Hours CHECK (LectureHours >= 0 AND LabHours >= 0)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS Rooms (
		RoomId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
		Name VARCHAR(50) NOT NULL UNIQUE,
		Building VARCHAR(100) NOT NULL DEFAULT '',
		Capacity INT NOT NULL DEFAULT 0,
		RoomType VARCHAR(50) NOT NULL DEFAULT 'General',
		IsActive BOOLEAN NOT NULL DEFAULT 1,
		CONSTRAINT CK_Rooms_Capacity CHECK (Capacity >= 0)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS FacultyLoadLimits (
		FacultyId INT NOT NULL PRIMARY KEY,
		MaxUnits INT NOT NULL,
		OverloadApproved BOOLEAN NOT NULL DEFAULT 0,
		OverloadStatus VARCHAR(20) NOT NULL DEFAULT 'Pending',
		CONSTRAINT FK_FacultyLoadLimits_Users FOREIGN KEY (FacultyId) REFERENCES Users(UserId),
		CONSTRAINT CK_FacultyLoadLimits_MaxUnits CHECK (MaxUnits > 0)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS Schedules (
		ScheduleId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
		SubjectId INT NOT NULL,
		FacultyId INT NOT NULL,
		AcademicTermId INT NULL,
		Section VARCHAR(50) NOT NULL,
		Days VARCHAR(100) NOT NULL,
		StartTime TIME NOT NULL,
		EndTime TIME NOT NULL,
		Room VARCHAR(50) NOT NULL,
		ExpectedEnrollment INT NOT NULL DEFAULT 0,
		Status VARCHAR(20) NOT NULL DEFAULT 'Draft',
		CONSTRAINT FK_Schedules_Rooms FOREIGN KEY (Room) REFERENCES Rooms(Name) ON UPDATE CASCADE,
		CONSTRAINT FK_Schedules_Subjects FOREIGN KEY (SubjectId) REFERENCES Subjects(SubjectId),
		CONSTRAINT FK_Schedules_Faculty FOREIGN KEY (FacultyId) REFERENCES Users(UserId),
		CONSTRAINT FK_Schedules_AcademicTerms FOREIGN KEY (AcademicTermId) REFERENCES AcademicTerms(AcademicTermId),
		CONSTRAINT CK_Schedules_TimeRange CHECK (EndTime > StartTime),
		CONSTRAINT CK_Schedules_Enrollment CHECK (ExpectedEnrollment >= 0),
        INDEX IX_Schedules_FacultyTime (FacultyId, Days, StartTime, EndTime),
        INDEX IX_Schedules_RoomTime (Room, Days, StartTime, EndTime),
        INDEX IX_Schedules_Term (AcademicTermId, Status)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS SubjectOfferings (
		SubjectOfferingId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
		SubjectId INT NOT NULL,
		AcademicTermId INT NOT NULL,
		ProgramId INT NOT NULL,
		YearLevel VARCHAR(30) NOT NULL,
		Sections VARCHAR(400) NOT NULL DEFAULT '',
		ClassCode VARCHAR(60) NOT NULL DEFAULT '',
		Days VARCHAR(100) NOT NULL DEFAULT '',
		StartTime TIME NULL,
		EndTime TIME NULL,
		Room VARCHAR(100) NOT NULL DEFAULT '',
		Units INT NOT NULL DEFAULT 0,
		Status VARCHAR(20) NOT NULL DEFAULT 'Active',
		CONSTRAINT FK_SubjectOfferings_Subjects FOREIGN KEY (SubjectId) REFERENCES Subjects(SubjectId),
		CONSTRAINT FK_SubjectOfferings_AcademicTerms FOREIGN KEY (AcademicTermId) REFERENCES AcademicTerms(AcademicTermId),
		CONSTRAINT FK_SubjectOfferings_Programs FOREIGN KEY (ProgramId) REFERENCES Programs(ProgramId)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS ScheduleChangeRequests (
		RequestId INT AUTO_INCREMENT NOT NULL PRIMARY KEY,
		ScheduleId INT NOT NULL,
		FacultyId INT NOT NULL,
		ChangeType VARCHAR(40) NOT NULL,
		ProposedDays VARCHAR(100) NOT NULL,
		ProposedStartTime TIME NOT NULL,
		ProposedEndTime TIME NOT NULL,
		ProposedRoom VARCHAR(50) NOT NULL,
		Reason VARCHAR(1000) NOT NULL,
		Status VARCHAR(20) NOT NULL DEFAULT 'Pending',
		SubmittedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
		ReviewedAt DATETIME NULL,
		CONSTRAINT FK_ChangeRequests_Schedules FOREIGN KEY (ScheduleId) REFERENCES Schedules(ScheduleId),
		CONSTRAINT FK_ChangeRequests_Faculty FOREIGN KEY (FacultyId) REFERENCES Users(UserId)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS ApplicationSettings (
		SettingKey VARCHAR(100) NOT NULL PRIMARY KEY,
		SettingValue VARCHAR(4000) NOT NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS FacultyOverloadRequests (
    RequestId INT AUTO_INCREMENT PRIMARY KEY,
    FacultyId INT NOT NULL,
    SubjectId INT NOT NULL,
    RequestedUnits INT NOT NULL,
    CurrentUnits INT NOT NULL,
    MaximumUnits INT NOT NULL,
    Reason VARCHAR(1000) NOT NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'Pending',
    SubmittedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ReviewedAt DATETIME NULL,
    CONSTRAINT FK_OverloadRequests_Faculty FOREIGN KEY (FacultyId) REFERENCES Users(UserId),
    CONSTRAINT FK_OverloadRequests_Subject FOREIGN KEY (SubjectId) REFERENCES Subjects(SubjectId),
    CHECK (RequestedUnits > 0),
    CHECK (Status IN ('Pending', 'Approved', 'Rejected'))
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS FacultyProfilePreferences (
    FacultyId INT PRIMARY KEY,
    ContactNumber VARCHAR(40) NOT NULL DEFAULT '',
    ConsultationHours VARCHAR(160) NOT NULL DEFAULT '',
    CONSTRAINT FK_ProfilePreferences_Faculty FOREIGN KEY (FacultyId) REFERENCES Users(UserId)
) ENGINE=InnoDB;

INSERT INTO Roles (RoleId, RoleName) VALUES (1, 'Admin'), (2, 'Registrar'), (3, 'Faculty')
ON DUPLICATE KEY UPDATE RoleName = VALUES(RoleName);
