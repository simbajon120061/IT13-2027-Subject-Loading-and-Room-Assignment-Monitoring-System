-- Subject Loading and Room Assignment System - demonstration data
-- Run Database/MySqlSchema.sql FIRST, then execute this entire file in MySQL Workbench.
-- If App.config uses another database name, change USE below to match.
-- This file is manual demo setup; the application never runs it automatically.
-- All demo application accounts use password: Demo@123
-- These are application logins, not MySQL server accounts.
-- Demo records use DEMO- codes, demo.* usernames, and @demo.example email addresses.
-- Reruns skip existing records, including records edited during a demonstration.
-- Existing account passwords, settings and non-demo data are not reset or deleted.
-- Includes six Conflict schedules (three overlapping pairs), two Draft schedules,
-- pending/approved/rejected requests, and locked/inactive account examples.

USE SubjectLoadingDB;
SET NAMES utf8mb4;
START TRANSACTION;


-- 1. Roles, departments and academic programs


INSERT INTO Roles (RoleId, RoleName)
SELECT 1, 'Admin'
WHERE NOT EXISTS (SELECT 1 FROM Roles WHERE RoleId = 1);

INSERT INTO Roles (RoleId, RoleName)
SELECT 2, 'Registrar'
WHERE NOT EXISTS (SELECT 1 FROM Roles WHERE RoleId = 2);

INSERT INTO Roles (RoleId, RoleName)
SELECT 3, 'Faculty'
WHERE NOT EXISTS (SELECT 1 FROM Roles WHERE RoleId = 3);

INSERT INTO Departments (Code, Name)
SELECT 'DEMO-CCS', 'Demo - College of Computer Studies'
WHERE NOT EXISTS (SELECT 1 FROM Departments WHERE Code = 'DEMO-CCS');

SET @dept_ccs = (SELECT DepartmentId FROM Departments WHERE Code = 'DEMO-CCS' LIMIT 1);

INSERT INTO Departments (Code, Name)
SELECT 'DEMO-CBA', 'Demo - College of Business Administration'
WHERE NOT EXISTS (SELECT 1 FROM Departments WHERE Code = 'DEMO-CBA');

SET @dept_cba = (SELECT DepartmentId FROM Departments WHERE Code = 'DEMO-CBA' LIMIT 1);

INSERT INTO Departments (Code, Name)
SELECT 'DEMO-COE', 'Demo - College of Education'
WHERE NOT EXISTS (SELECT 1 FROM Departments WHERE Code = 'DEMO-COE');

SET @dept_coe = (SELECT DepartmentId FROM Departments WHERE Code = 'DEMO-COE' LIMIT 1);

INSERT INTO Programs (DepartmentId, Code, Name, IsActive)
SELECT @dept_ccs, 'DEMO-BSIT', 'Demo - Bachelor of Science in Information Technology', 1
WHERE NOT EXISTS (SELECT 1 FROM Programs WHERE Code = 'DEMO-BSIT');

SET @program_it = (SELECT ProgramId FROM Programs WHERE Code = 'DEMO-BSIT' LIMIT 1);

INSERT INTO Programs (DepartmentId, Code, Name, IsActive)
SELECT @dept_cba, 'DEMO-BSBA', 'Demo - Bachelor of Science in Business Administration', 1
WHERE NOT EXISTS (SELECT 1 FROM Programs WHERE Code = 'DEMO-BSBA');

SET @program_ba = (SELECT ProgramId FROM Programs WHERE Code = 'DEMO-BSBA' LIMIT 1);

INSERT INTO Programs (DepartmentId, Code, Name, IsActive)
SELECT @dept_coe, 'DEMO-BSED', 'Demo - Bachelor of Secondary Education', 1
WHERE NOT EXISTS (SELECT 1 FROM Programs WHERE Code = 'DEMO-BSED');

SET @program_ed = (SELECT ProgramId FROM Programs WHERE Code = 'DEMO-BSED' LIMIT 1);


-- 2. Academic terms and six sections


INSERT INTO AcademicTerms (Name, StartDate, EndDate, IsCurrent)
SELECT 'DEMO AY 2026-2027 - 1st Semester', '2026-08-03', '2026-12-18', IF((SELECT COUNT(*) FROM AcademicTerms t WHERE t.IsCurrent = 1) = 0, 1, 0)
WHERE NOT EXISTS (SELECT 1 FROM AcademicTerms WHERE Name = 'DEMO AY 2026-2027 - 1st Semester');

SET @demo_term = (SELECT AcademicTermId FROM AcademicTerms WHERE Name = 'DEMO AY 2026-2027 - 1st Semester' LIMIT 1);

INSERT INTO AcademicTerms (Name, StartDate, EndDate, IsCurrent)
SELECT 'DEMO AY 2026-2027 - 2nd Semester', '2027-01-11', '2027-05-21', 0
WHERE NOT EXISTS (SELECT 1 FROM AcademicTerms WHERE Name = 'DEMO AY 2026-2027 - 2nd Semester');

INSERT INTO AcademicSections (SectionCode, ProgramCode, ProgramName, YearLevel, MaxCapacity, IsActive)
SELECT 'DEMO-IT1A', 'DEMO-BSIT', 'Demo - Bachelor of Science in Information Technology', '1st Year', 30, 1
WHERE NOT EXISTS (SELECT 1 FROM AcademicSections WHERE SectionCode = 'DEMO-IT1A');

INSERT INTO AcademicSections (SectionCode, ProgramCode, ProgramName, YearLevel, MaxCapacity, IsActive)
SELECT 'DEMO-IT1B', 'DEMO-BSIT', 'Demo - Bachelor of Science in Information Technology', '1st Year', 28, 1
WHERE NOT EXISTS (SELECT 1 FROM AcademicSections WHERE SectionCode = 'DEMO-IT1B');

INSERT INTO AcademicSections (SectionCode, ProgramCode, ProgramName, YearLevel, MaxCapacity, IsActive)
SELECT 'DEMO-IT2A', 'DEMO-BSIT', 'Demo - Bachelor of Science in Information Technology', '2nd Year', 32, 1
WHERE NOT EXISTS (SELECT 1 FROM AcademicSections WHERE SectionCode = 'DEMO-IT2A');

INSERT INTO AcademicSections (SectionCode, ProgramCode, ProgramName, YearLevel, MaxCapacity, IsActive)
SELECT 'DEMO-BA1A', 'DEMO-BSBA', 'Demo - Bachelor of Science in Business Administration', '1st Year', 32, 1
WHERE NOT EXISTS (SELECT 1 FROM AcademicSections WHERE SectionCode = 'DEMO-BA1A');

INSERT INTO AcademicSections (SectionCode, ProgramCode, ProgramName, YearLevel, MaxCapacity, IsActive)
SELECT 'DEMO-ED1A', 'DEMO-BSED', 'Demo - Bachelor of Secondary Education', '1st Year', 30, 1
WHERE NOT EXISTS (SELECT 1 FROM AcademicSections WHERE SectionCode = 'DEMO-ED1A');

INSERT INTO AcademicSections (SectionCode, ProgramCode, ProgramName, YearLevel, MaxCapacity, IsActive)
SELECT 'DEMO-ED2A', 'DEMO-BSED', 'Demo - Bachelor of Secondary Education', '2nd Year', 25, 1
WHERE NOT EXISTS (SELECT 1 FROM AcademicSections WHERE SectionCode = 'DEMO-ED2A');


-- 3. Demo user accounts (PBKDF2-SHA1, 10,000 iterations, salt:hash format)


INSERT INTO Users (Username, PasswordHash, first_name, middle_name, last_name, Email, RoleId, DepartmentId, Status, FailedAttempts)
SELECT 'demo.admin', 'VnEoDwMisxqYE9ZY+jmONQ==:WlduNcB2ddUDmMp6lFo1PF17S86tQIM72IsQY9YQHuM=', 'Demo', 'System', 'Administrator', 'admin@demo.example', 1, NULL, 'Active', 0
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'demo.admin' OR Email = 'admin@demo.example');

SET @user_admin = (SELECT UserId FROM Users WHERE Username = 'demo.admin' LIMIT 1);

INSERT INTO Users (Username, PasswordHash, first_name, middle_name, last_name, Email, RoleId, DepartmentId, Status, FailedAttempts)
SELECT 'demo.registrar', 'qV3CGebb0t2PzAXkpZ9vkA==:03Y2dHHsOOnbPdnyxZCA7D0QTN6xsC4VCzCI33QtPUk=', 'Demo', '', 'Registrar', 'registrar@demo.example', 2, NULL, 'Active', 0
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'demo.registrar' OR Email = 'registrar@demo.example');

SET @user_registrar = (SELECT UserId FROM Users WHERE Username = 'demo.registrar' LIMIT 1);

INSERT INTO Users (Username, PasswordHash, first_name, middle_name, last_name, Email, RoleId, DepartmentId, Status, FailedAttempts)
SELECT 'demo.santos', 'FbGCqldnLCGle5JsDn29vQ==:wQKHRfFt7mFekXvth/ZAWZTHmDobTUcL3DnHKIMGPPA=', 'Maria', '', 'Santos', 'santos@demo.example', 3, @dept_ccs, 'Active', 0
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'demo.santos' OR Email = 'santos@demo.example');

SET @user_santos = (SELECT UserId FROM Users WHERE Username = 'demo.santos' LIMIT 1);

INSERT INTO Users (Username, PasswordHash, first_name, middle_name, last_name, Email, RoleId, DepartmentId, Status, FailedAttempts)
SELECT 'demo.reyes', 'xTQrlrOgvFLL6pjL62KE7g==:FImcLYTS53PT+HS/6QdhtRa4l4klUL4bOf6gB9jfiz0=', 'Jose', '', 'Reyes', 'reyes@demo.example', 3, @dept_ccs, 'Active', 0
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'demo.reyes' OR Email = 'reyes@demo.example');

SET @user_reyes = (SELECT UserId FROM Users WHERE Username = 'demo.reyes' LIMIT 1);

INSERT INTO Users (Username, PasswordHash, first_name, middle_name, last_name, Email, RoleId, DepartmentId, Status, FailedAttempts)
SELECT 'demo.cruz', 'RI/zrUewdY1U2UjOX6aEGA==:qHp52549X2WSQwcieZbaHJDcXiof7Krfz9Sq0KH7SJc=', 'Ana', '', 'Cruz', 'cruz@demo.example', 3, @dept_cba, 'Active', 0
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'demo.cruz' OR Email = 'cruz@demo.example');

SET @user_cruz = (SELECT UserId FROM Users WHERE Username = 'demo.cruz' LIMIT 1);

INSERT INTO Users (Username, PasswordHash, first_name, middle_name, last_name, Email, RoleId, DepartmentId, Status, FailedAttempts)
SELECT 'demo.garcia', 'hmdXW1aklyZ+DIBhYNlERQ==:BF5QfNCilIg4wuLsizFHAwgowBqwQFPvmwS5tVfRK5Q=', 'Paolo', '', 'Garcia', 'garcia@demo.example', 3, @dept_coe, 'Active', 0
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'demo.garcia' OR Email = 'garcia@demo.example');

SET @user_garcia = (SELECT UserId FROM Users WHERE Username = 'demo.garcia' LIMIT 1);

INSERT INTO Users (Username, PasswordHash, first_name, middle_name, last_name, Email, RoleId, DepartmentId, Status, FailedAttempts)
SELECT 'demo.lim', 'LBXhtxy8pnlKUjF31ng/8Q==:uZSR5HjafXPl/nrv3IBYKDwOe5MLVYdHtJ3fWuem/TU=', 'Sofia', '', 'Lim', 'lim@demo.example', 3, @dept_coe, 'Active', 0
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'demo.lim' OR Email = 'lim@demo.example');

SET @user_lim = (SELECT UserId FROM Users WHERE Username = 'demo.lim' LIMIT 1);

INSERT INTO Users (Username, PasswordHash, first_name, middle_name, last_name, Email, RoleId, DepartmentId, Status, FailedAttempts)
SELECT 'demo.mendoza', 'rWeRB5FMEdgtb0kp0iaEXA==:9/Bn6ZZtLJMo+YVZ+H9FSn+fyf0t/D01EhiEE7m5bZ8=', 'Carlo', '', 'Mendoza', 'mendoza@demo.example', 3, @dept_ccs, 'Active', 0
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'demo.mendoza' OR Email = 'mendoza@demo.example');

SET @user_mendoza = (SELECT UserId FROM Users WHERE Username = 'demo.mendoza' LIMIT 1);

INSERT INTO Users (Username, PasswordHash, first_name, middle_name, last_name, Email, RoleId, DepartmentId, Status, FailedAttempts)
SELECT 'demo.locked', 'oz9nDJKrqdlUmbq/Nfe41A==:TyWwuLhcoHXN3uQ4E/l1G4eT6WeM0a8HiHJX1Ob75Hg=', 'Demo', 'Locked', 'Faculty', 'locked@demo.example', 3, @dept_ccs, 'Locked', 5
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'demo.locked' OR Email = 'locked@demo.example');

SET @user_locked = (SELECT UserId FROM Users WHERE Username = 'demo.locked' LIMIT 1);

INSERT INTO Users (Username, PasswordHash, first_name, middle_name, last_name, Email, RoleId, DepartmentId, Status, FailedAttempts)
SELECT 'demo.inactive', '4SrwKLT+hKOpc2zoxNX5LA==:924dELIkwy7XUIyWhFTWmuQPN0rKFelIoJAKWKnXAdo=', 'Demo', 'Inactive', 'Faculty', 'inactive@demo.example', 3, @dept_cba, 'Inactive', 0
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'demo.inactive' OR Email = 'inactive@demo.example');

SET @user_inactive = (SELECT UserId FROM Users WHERE Username = 'demo.inactive' LIMIT 1);


-- 4. Subjects and prerequisites


INSERT INTO Subjects (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel, PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
SELECT 'DEMO-IT101', 'Introduction to Computing', 3, 3, 0, @dept_ccs, '1st Year', NULL, 0, 1, 'Active'
WHERE NOT EXISTS (SELECT 1 FROM Subjects WHERE Code = 'DEMO-IT101');

SET @subject_IT101 = (SELECT SubjectId FROM Subjects WHERE Code = 'DEMO-IT101' LIMIT 1);

INSERT INTO Subjects (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel, PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
SELECT 'DEMO-IT102', 'Computer Programming 1', 3, 2, 3, @dept_ccs, '1st Year', NULL, 1, 1, 'Active'
WHERE NOT EXISTS (SELECT 1 FROM Subjects WHERE Code = 'DEMO-IT102');

SET @subject_IT102 = (SELECT SubjectId FROM Subjects WHERE Code = 'DEMO-IT102' LIMIT 1);

INSERT INTO Subjects (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel, PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
SELECT 'DEMO-IT103', 'Discrete Mathematics', 3, 3, 0, @dept_ccs, '1st Year', NULL, 0, 1, 'Active'
WHERE NOT EXISTS (SELECT 1 FROM Subjects WHERE Code = 'DEMO-IT103');

SET @subject_IT103 = (SELECT SubjectId FROM Subjects WHERE Code = 'DEMO-IT103' LIMIT 1);

INSERT INTO Subjects (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel, PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
SELECT 'DEMO-IT201', 'Object-Oriented Programming', 3, 2, 3, @dept_ccs, '2nd Year', @subject_IT102, 1, 1, 'Active'
WHERE NOT EXISTS (SELECT 1 FROM Subjects WHERE Code = 'DEMO-IT201');

SET @subject_IT201 = (SELECT SubjectId FROM Subjects WHERE Code = 'DEMO-IT201' LIMIT 1);

INSERT INTO Subjects (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel, PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
SELECT 'DEMO-IT202', 'Data Structures and Algorithms', 3, 2, 3, @dept_ccs, '2nd Year', @subject_IT102, 1, 1, 'Active'
WHERE NOT EXISTS (SELECT 1 FROM Subjects WHERE Code = 'DEMO-IT202');

SET @subject_IT202 = (SELECT SubjectId FROM Subjects WHERE Code = 'DEMO-IT202' LIMIT 1);

INSERT INTO Subjects (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel, PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
SELECT 'DEMO-IT203', 'Database Management Systems', 3, 2, 3, @dept_ccs, '2nd Year', @subject_IT102, 1, 1, 'Active'
WHERE NOT EXISTS (SELECT 1 FROM Subjects WHERE Code = 'DEMO-IT203');

SET @subject_IT203 = (SELECT SubjectId FROM Subjects WHERE Code = 'DEMO-IT203' LIMIT 1);

INSERT INTO Subjects (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel, PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
SELECT 'DEMO-BA101', 'Principles of Management', 3, 3, 0, @dept_cba, '1st Year', NULL, 0, 1, 'Active'
WHERE NOT EXISTS (SELECT 1 FROM Subjects WHERE Code = 'DEMO-BA101');

SET @subject_BA101 = (SELECT SubjectId FROM Subjects WHERE Code = 'DEMO-BA101' LIMIT 1);

INSERT INTO Subjects (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel, PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
SELECT 'DEMO-BA102', 'Financial Accounting', 3, 3, 0, @dept_cba, '1st Year', NULL, 0, 1, 'Active'
WHERE NOT EXISTS (SELECT 1 FROM Subjects WHERE Code = 'DEMO-BA102');

SET @subject_BA102 = (SELECT SubjectId FROM Subjects WHERE Code = 'DEMO-BA102' LIMIT 1);

INSERT INTO Subjects (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel, PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
SELECT 'DEMO-BA103', 'Principles of Marketing', 3, 3, 0, @dept_cba, '1st Year', NULL, 0, 1, 'Active'
WHERE NOT EXISTS (SELECT 1 FROM Subjects WHERE Code = 'DEMO-BA103');

SET @subject_BA103 = (SELECT SubjectId FROM Subjects WHERE Code = 'DEMO-BA103' LIMIT 1);

INSERT INTO Subjects (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel, PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
SELECT 'DEMO-ED101', 'Foundations of Education', 3, 3, 0, @dept_coe, '1st Year', NULL, 0, 1, 'Active'
WHERE NOT EXISTS (SELECT 1 FROM Subjects WHERE Code = 'DEMO-ED101');

SET @subject_ED101 = (SELECT SubjectId FROM Subjects WHERE Code = 'DEMO-ED101' LIMIT 1);

INSERT INTO Subjects (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel, PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
SELECT 'DEMO-ED102', 'Child and Adolescent Development', 3, 3, 0, @dept_coe, '1st Year', NULL, 0, 1, 'Active'
WHERE NOT EXISTS (SELECT 1 FROM Subjects WHERE Code = 'DEMO-ED102');

SET @subject_ED102 = (SELECT SubjectId FROM Subjects WHERE Code = 'DEMO-ED102' LIMIT 1);

INSERT INTO Subjects (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel, PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
SELECT 'DEMO-ED201', 'Curriculum Development', 3, 3, 0, @dept_coe, '2nd Year', @subject_ED101, 0, 1, 'Active'
WHERE NOT EXISTS (SELECT 1 FROM Subjects WHERE Code = 'DEMO-ED201');

SET @subject_ED201 = (SELECT SubjectId FROM Subjects WHERE Code = 'DEMO-ED201' LIMIT 1);

INSERT INTO Subjects (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel, PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
SELECT 'DEMO-GE101', 'Purposive Communication', 3, 3, 0, @dept_coe, '1st Year', NULL, 0, 1, 'Active'
WHERE NOT EXISTS (SELECT 1 FROM Subjects WHERE Code = 'DEMO-GE101');

SET @subject_GE101 = (SELECT SubjectId FROM Subjects WHERE Code = 'DEMO-GE101' LIMIT 1);

INSERT INTO Subjects (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel, PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
SELECT 'DEMO-GE102', 'Mathematics in the Modern World', 3, 3, 0, @dept_ccs, '1st Year', NULL, 0, 1, 'Active'
WHERE NOT EXISTS (SELECT 1 FROM Subjects WHERE Code = 'DEMO-GE102');

SET @subject_GE102 = (SELECT SubjectId FROM Subjects WHERE Code = 'DEMO-GE102' LIMIT 1);


-- 5. Rooms (one inactive room demonstrates inventory filtering)


INSERT INTO Rooms (Name, Building, Capacity, RoomType, IsActive)
SELECT 'DEMO-R101', 'Main Building', 45, 'Lecture', 1
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE Name = 'DEMO-R101');

INSERT INTO Rooms (Name, Building, Capacity, RoomType, IsActive)
SELECT 'DEMO-R102', 'Main Building', 40, 'Lecture', 1
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE Name = 'DEMO-R102');

INSERT INTO Rooms (Name, Building, Capacity, RoomType, IsActive)
SELECT 'DEMO-R201', 'Business Building', 40, 'Lecture', 1
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE Name = 'DEMO-R201');

INSERT INTO Rooms (Name, Building, Capacity, RoomType, IsActive)
SELECT 'DEMO-LAB1', 'IT Building', 35, 'Computer Lab', 1
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE Name = 'DEMO-LAB1');

INSERT INTO Rooms (Name, Building, Capacity, RoomType, IsActive)
SELECT 'DEMO-LAB2', 'IT Building', 35, 'Computer Lab', 1
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE Name = 'DEMO-LAB2');

INSERT INTO Rooms (Name, Building, Capacity, RoomType, IsActive)
SELECT 'DEMO-SCI1', 'Science Building', 30, 'Science Lab', 1
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE Name = 'DEMO-SCI1');

INSERT INTO Rooms (Name, Building, Capacity, RoomType, IsActive)
SELECT 'DEMO-SEMINAR', 'Main Building', 60, 'Seminar', 1
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE Name = 'DEMO-SEMINAR');

INSERT INTO Rooms (Name, Building, Capacity, RoomType, IsActive)
SELECT 'DEMO-R999', 'Annex', 0, 'General', 0
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE Name = 'DEMO-R999');


-- 6. Faculty unit limits and contact preferences


INSERT INTO FacultyLoadLimits (FacultyId, MaxUnits, OverloadApproved, OverloadStatus)
SELECT @user_santos, 12, 1, 'Approved'
WHERE NOT EXISTS (SELECT 1 FROM FacultyLoadLimits WHERE FacultyId = @user_santos);

INSERT INTO FacultyProfilePreferences (FacultyId, ContactNumber, ConsultationHours)
SELECT @user_santos, '09000000002', 'Friday 13:00-15:00'
WHERE NOT EXISTS (SELECT 1 FROM FacultyProfilePreferences WHERE FacultyId = @user_santos);

INSERT INTO FacultyLoadLimits (FacultyId, MaxUnits, OverloadApproved, OverloadStatus)
SELECT @user_reyes, 15, 0, 'Pending'
WHERE NOT EXISTS (SELECT 1 FROM FacultyLoadLimits WHERE FacultyId = @user_reyes);

INSERT INTO FacultyProfilePreferences (FacultyId, ContactNumber, ConsultationHours)
SELECT @user_reyes, '09000000003', 'Friday 13:00-15:00'
WHERE NOT EXISTS (SELECT 1 FROM FacultyProfilePreferences WHERE FacultyId = @user_reyes);

INSERT INTO FacultyLoadLimits (FacultyId, MaxUnits, OverloadApproved, OverloadStatus)
SELECT @user_cruz, 24, 0, 'Pending'
WHERE NOT EXISTS (SELECT 1 FROM FacultyLoadLimits WHERE FacultyId = @user_cruz);

INSERT INTO FacultyProfilePreferences (FacultyId, ContactNumber, ConsultationHours)
SELECT @user_cruz, '09000000004', 'Friday 13:00-15:00'
WHERE NOT EXISTS (SELECT 1 FROM FacultyProfilePreferences WHERE FacultyId = @user_cruz);

INSERT INTO FacultyLoadLimits (FacultyId, MaxUnits, OverloadApproved, OverloadStatus)
SELECT @user_garcia, 9, 0, 'Rejected'
WHERE NOT EXISTS (SELECT 1 FROM FacultyLoadLimits WHERE FacultyId = @user_garcia);

INSERT INTO FacultyProfilePreferences (FacultyId, ContactNumber, ConsultationHours)
SELECT @user_garcia, '09000000005', 'Friday 13:00-15:00'
WHERE NOT EXISTS (SELECT 1 FROM FacultyProfilePreferences WHERE FacultyId = @user_garcia);

INSERT INTO FacultyLoadLimits (FacultyId, MaxUnits, OverloadApproved, OverloadStatus)
SELECT @user_lim, 24, 0, 'Pending'
WHERE NOT EXISTS (SELECT 1 FROM FacultyLoadLimits WHERE FacultyId = @user_lim);

INSERT INTO FacultyProfilePreferences (FacultyId, ContactNumber, ConsultationHours)
SELECT @user_lim, '09000000006', 'Friday 13:00-15:00'
WHERE NOT EXISTS (SELECT 1 FROM FacultyProfilePreferences WHERE FacultyId = @user_lim);

INSERT INTO FacultyLoadLimits (FacultyId, MaxUnits, OverloadApproved, OverloadStatus)
SELECT @user_mendoza, 24, 0, 'Pending'
WHERE NOT EXISTS (SELECT 1 FROM FacultyLoadLimits WHERE FacultyId = @user_mendoza);

INSERT INTO FacultyProfilePreferences (FacultyId, ContactNumber, ConsultationHours)
SELECT @user_mendoza, '09000000007', 'Friday 13:00-15:00'
WHERE NOT EXISTS (SELECT 1 FROM FacultyProfilePreferences WHERE FacultyId = @user_mendoza);


-- 7. Class schedules: 14 Published, 2 Draft, 6 Conflict


-- The three deliberate conflict pairs are:
-- ROOM: BA101/BA1A and GE101/ED2A, Monday 08:30-09:00 in DEMO-R201.
-- FACULTY: IT102/IT1B and GE101/ED2A, Tuesday 08:30-09:00 for Jose Reyes.
-- SECTION: GE101/IT1A and IT103/IT1A, Tuesday 13:30-14:00.
-- Use Conflict Monitoring to demonstrate detection and resolve these assignments.
-- Other schedules do not overlap by faculty, room or section.
-- Maria Santos has 15 assigned units against a 12-unit cap, with approved overload.

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_IT101, @user_santos, @demo_term, 'DEMO-IT1A', 'Monday,Wednesday', '08:00:00', '09:00:00', 'DEMO-R101', 30, 'Published'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_IT101 AND FacultyId = @user_santos AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1A' AND Days = 'Monday,Wednesday');

SET @s01 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_IT101 AND FacultyId = @user_santos AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1A' AND Days = 'Monday,Wednesday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_IT101, @user_santos, @demo_term, 'DEMO-IT1B', 'Monday,Wednesday', '09:00:00', '10:00:00', 'DEMO-R101', 28, 'Published'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_IT101 AND FacultyId = @user_santos AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1B' AND Days = 'Monday,Wednesday');

SET @s02 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_IT101 AND FacultyId = @user_santos AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1B' AND Days = 'Monday,Wednesday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_IT201, @user_santos, @demo_term, 'DEMO-IT2A', 'Tuesday,Thursday', '08:00:00', '09:00:00', 'DEMO-LAB1', 32, 'Published'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_IT201 AND FacultyId = @user_santos AND AcademicTermId = @demo_term AND Section = 'DEMO-IT2A' AND Days = 'Tuesday,Thursday');

SET @s03 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_IT201 AND FacultyId = @user_santos AND AcademicTermId = @demo_term AND Section = 'DEMO-IT2A' AND Days = 'Tuesday,Thursday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_IT203, @user_santos, @demo_term, 'DEMO-IT2A', 'Tuesday,Thursday', '09:00:00', '10:00:00', 'DEMO-LAB1', 32, 'Published'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_IT203 AND FacultyId = @user_santos AND AcademicTermId = @demo_term AND Section = 'DEMO-IT2A' AND Days = 'Tuesday,Thursday');

SET @s04 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_IT203 AND FacultyId = @user_santos AND AcademicTermId = @demo_term AND Section = 'DEMO-IT2A' AND Days = 'Tuesday,Thursday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_IT102, @user_santos, @demo_term, 'DEMO-IT1A', 'Friday', '08:00:00', '11:00:00', 'DEMO-LAB1', 30, 'Published'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_IT102 AND FacultyId = @user_santos AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1A' AND Days = 'Friday');

SET @s05 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_IT102 AND FacultyId = @user_santos AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1A' AND Days = 'Friday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_IT102, @user_reyes, @demo_term, 'DEMO-IT1B', 'Tuesday,Thursday', '08:00:00', '09:00:00', 'DEMO-LAB2', 28, 'Conflict'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_IT102 AND FacultyId = @user_reyes AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1B' AND Days = 'Tuesday,Thursday');

SET @s06 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_IT102 AND FacultyId = @user_reyes AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1B' AND Days = 'Tuesday,Thursday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_IT202, @user_reyes, @demo_term, 'DEMO-IT2A', 'Monday,Wednesday', '10:00:00', '11:00:00', 'DEMO-LAB2', 32, 'Draft'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_IT202 AND FacultyId = @user_reyes AND AcademicTermId = @demo_term AND Section = 'DEMO-IT2A' AND Days = 'Monday,Wednesday');

SET @s07 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_IT202 AND FacultyId = @user_reyes AND AcademicTermId = @demo_term AND Section = 'DEMO-IT2A' AND Days = 'Monday,Wednesday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_GE102, @user_reyes, @demo_term, 'DEMO-IT1A', 'Monday,Wednesday', '11:00:00', '12:00:00', 'DEMO-R101', 30, 'Published'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_GE102 AND FacultyId = @user_reyes AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1A' AND Days = 'Monday,Wednesday');

SET @s08 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_GE102 AND FacultyId = @user_reyes AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1A' AND Days = 'Monday,Wednesday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_GE102, @user_reyes, @demo_term, 'DEMO-IT1B', 'Monday,Wednesday', '13:00:00', '14:00:00', 'DEMO-R101', 28, 'Published'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_GE102 AND FacultyId = @user_reyes AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1B' AND Days = 'Monday,Wednesday');

SET @s09 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_GE102 AND FacultyId = @user_reyes AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1B' AND Days = 'Monday,Wednesday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_BA101, @user_cruz, @demo_term, 'DEMO-BA1A', 'Monday,Wednesday', '08:00:00', '09:00:00', 'DEMO-R201', 32, 'Conflict'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_BA101 AND FacultyId = @user_cruz AND AcademicTermId = @demo_term AND Section = 'DEMO-BA1A' AND Days = 'Monday,Wednesday');

SET @s10 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_BA101 AND FacultyId = @user_cruz AND AcademicTermId = @demo_term AND Section = 'DEMO-BA1A' AND Days = 'Monday,Wednesday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_BA102, @user_cruz, @demo_term, 'DEMO-BA1A', 'Tuesday,Thursday', '08:00:00', '09:00:00', 'DEMO-R201', 32, 'Published'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_BA102 AND FacultyId = @user_cruz AND AcademicTermId = @demo_term AND Section = 'DEMO-BA1A' AND Days = 'Tuesday,Thursday');

SET @s11 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_BA102 AND FacultyId = @user_cruz AND AcademicTermId = @demo_term AND Section = 'DEMO-BA1A' AND Days = 'Tuesday,Thursday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_BA103, @user_cruz, @demo_term, 'DEMO-BA1A', 'Friday', '08:00:00', '11:00:00', 'DEMO-R201', 32, 'Published'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_BA103 AND FacultyId = @user_cruz AND AcademicTermId = @demo_term AND Section = 'DEMO-BA1A' AND Days = 'Friday');

SET @s12 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_BA103 AND FacultyId = @user_cruz AND AcademicTermId = @demo_term AND Section = 'DEMO-BA1A' AND Days = 'Friday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_ED101, @user_garcia, @demo_term, 'DEMO-ED1A', 'Monday,Wednesday', '08:00:00', '09:00:00', 'DEMO-R102', 30, 'Published'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_ED101 AND FacultyId = @user_garcia AND AcademicTermId = @demo_term AND Section = 'DEMO-ED1A' AND Days = 'Monday,Wednesday');

SET @s13 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_ED101 AND FacultyId = @user_garcia AND AcademicTermId = @demo_term AND Section = 'DEMO-ED1A' AND Days = 'Monday,Wednesday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_ED102, @user_garcia, @demo_term, 'DEMO-ED1A', 'Tuesday,Thursday', '08:00:00', '09:00:00', 'DEMO-R102', 30, 'Published'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_ED102 AND FacultyId = @user_garcia AND AcademicTermId = @demo_term AND Section = 'DEMO-ED1A' AND Days = 'Tuesday,Thursday');

SET @s14 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_ED102 AND FacultyId = @user_garcia AND AcademicTermId = @demo_term AND Section = 'DEMO-ED1A' AND Days = 'Tuesday,Thursday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_ED201, @user_garcia, @demo_term, 'DEMO-ED2A', 'Monday,Wednesday', '10:00:00', '11:00:00', 'DEMO-R102', 25, 'Draft'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_ED201 AND FacultyId = @user_garcia AND AcademicTermId = @demo_term AND Section = 'DEMO-ED2A' AND Days = 'Monday,Wednesday');

SET @s15 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_ED201 AND FacultyId = @user_garcia AND AcademicTermId = @demo_term AND Section = 'DEMO-ED2A' AND Days = 'Monday,Wednesday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_GE101, @user_lim, @demo_term, 'DEMO-IT1A', 'Tuesday,Thursday', '13:00:00', '14:00:00', 'DEMO-R101', 30, 'Conflict'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_GE101 AND FacultyId = @user_lim AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1A' AND Days = 'Tuesday,Thursday');

SET @s16 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_GE101 AND FacultyId = @user_lim AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1A' AND Days = 'Tuesday,Thursday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_GE101, @user_lim, @demo_term, 'DEMO-IT1B', 'Tuesday,Thursday', '14:00:00', '15:00:00', 'DEMO-R101', 28, 'Published'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_GE101 AND FacultyId = @user_lim AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1B' AND Days = 'Tuesday,Thursday');

SET @s17 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_GE101 AND FacultyId = @user_lim AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1B' AND Days = 'Tuesday,Thursday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_IT103, @user_mendoza, @demo_term, 'DEMO-IT1A', 'Monday,Wednesday', '14:00:00', '15:00:00', 'DEMO-R101', 30, 'Published'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_IT103 AND FacultyId = @user_mendoza AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1A' AND Days = 'Monday,Wednesday');

SET @s18 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_IT103 AND FacultyId = @user_mendoza AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1A' AND Days = 'Monday,Wednesday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_GE102, @user_mendoza, @demo_term, 'DEMO-ED1A', 'Monday,Wednesday', '13:00:00', '14:00:00', 'DEMO-R102', 30, 'Published'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_GE102 AND FacultyId = @user_mendoza AND AcademicTermId = @demo_term AND Section = 'DEMO-ED1A' AND Days = 'Monday,Wednesday');

SET @s19 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_GE102 AND FacultyId = @user_mendoza AND AcademicTermId = @demo_term AND Section = 'DEMO-ED1A' AND Days = 'Monday,Wednesday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_GE101, @user_lim, @demo_term, 'DEMO-ED2A', 'Monday', '08:30:00', '09:30:00', 'DEMO-R201', 25, 'Conflict'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_GE101 AND FacultyId = @user_lim AND AcademicTermId = @demo_term AND Section = 'DEMO-ED2A' AND Days = 'Monday');

SET @s20 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_GE101 AND FacultyId = @user_lim AND AcademicTermId = @demo_term AND Section = 'DEMO-ED2A' AND Days = 'Monday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_GE101, @user_reyes, @demo_term, 'DEMO-ED2A', 'Tuesday', '08:30:00', '09:30:00', 'DEMO-SEMINAR', 25, 'Conflict'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_GE101 AND FacultyId = @user_reyes AND AcademicTermId = @demo_term AND Section = 'DEMO-ED2A' AND Days = 'Tuesday');

SET @s21 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_GE101 AND FacultyId = @user_reyes AND AcademicTermId = @demo_term AND Section = 'DEMO-ED2A' AND Days = 'Tuesday' ORDER BY ScheduleId LIMIT 1);

INSERT INTO Schedules (SubjectId, FacultyId, AcademicTermId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
SELECT @subject_IT103, @user_mendoza, @demo_term, 'DEMO-IT1A', 'Tuesday', '13:30:00', '14:30:00', 'DEMO-SCI1', 30, 'Conflict'
WHERE NOT EXISTS (SELECT 1 FROM Schedules WHERE SubjectId = @subject_IT103 AND FacultyId = @user_mendoza AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1A' AND Days = 'Tuesday');

SET @s22 = (SELECT ScheduleId FROM Schedules WHERE SubjectId = @subject_IT103 AND FacultyId = @user_mendoza AND AcademicTermId = @demo_term AND Section = 'DEMO-IT1A' AND Days = 'Tuesday' ORDER BY ScheduleId LIMIT 1);


-- 8. Subject offerings grouped by program and year level


INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_IT101, @demo_term, @program_it, '1st Year', 'DEMO-IT1A, DEMO-IT1B', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_IT101 AND AcademicTermId = @demo_term AND ProgramId = @program_it AND YearLevel = '1st Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_IT201, @demo_term, @program_it, '2nd Year', 'DEMO-IT2A', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_IT201 AND AcademicTermId = @demo_term AND ProgramId = @program_it AND YearLevel = '2nd Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_IT203, @demo_term, @program_it, '2nd Year', 'DEMO-IT2A', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_IT203 AND AcademicTermId = @demo_term AND ProgramId = @program_it AND YearLevel = '2nd Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_IT102, @demo_term, @program_it, '1st Year', 'DEMO-IT1A, DEMO-IT1B', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_IT102 AND AcademicTermId = @demo_term AND ProgramId = @program_it AND YearLevel = '1st Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_IT202, @demo_term, @program_it, '2nd Year', 'DEMO-IT2A', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_IT202 AND AcademicTermId = @demo_term AND ProgramId = @program_it AND YearLevel = '2nd Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_GE102, @demo_term, @program_it, '1st Year', 'DEMO-IT1A, DEMO-IT1B', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_GE102 AND AcademicTermId = @demo_term AND ProgramId = @program_it AND YearLevel = '1st Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_BA101, @demo_term, @program_ba, '1st Year', 'DEMO-BA1A', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_BA101 AND AcademicTermId = @demo_term AND ProgramId = @program_ba AND YearLevel = '1st Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_BA102, @demo_term, @program_ba, '1st Year', 'DEMO-BA1A', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_BA102 AND AcademicTermId = @demo_term AND ProgramId = @program_ba AND YearLevel = '1st Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_BA103, @demo_term, @program_ba, '1st Year', 'DEMO-BA1A', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_BA103 AND AcademicTermId = @demo_term AND ProgramId = @program_ba AND YearLevel = '1st Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_ED101, @demo_term, @program_ed, '1st Year', 'DEMO-ED1A', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_ED101 AND AcademicTermId = @demo_term AND ProgramId = @program_ed AND YearLevel = '1st Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_ED102, @demo_term, @program_ed, '1st Year', 'DEMO-ED1A', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_ED102 AND AcademicTermId = @demo_term AND ProgramId = @program_ed AND YearLevel = '1st Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_ED201, @demo_term, @program_ed, '2nd Year', 'DEMO-ED2A', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_ED201 AND AcademicTermId = @demo_term AND ProgramId = @program_ed AND YearLevel = '2nd Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_GE101, @demo_term, @program_it, '1st Year', 'DEMO-IT1A, DEMO-IT1B', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_GE101 AND AcademicTermId = @demo_term AND ProgramId = @program_it AND YearLevel = '1st Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_IT103, @demo_term, @program_it, '1st Year', 'DEMO-IT1A', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_IT103 AND AcademicTermId = @demo_term AND ProgramId = @program_it AND YearLevel = '1st Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_GE102, @demo_term, @program_ed, '1st Year', 'DEMO-ED1A', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_GE102 AND AcademicTermId = @demo_term AND ProgramId = @program_ed AND YearLevel = '1st Year');

INSERT INTO SubjectOfferings (SubjectId, AcademicTermId, ProgramId, YearLevel, Sections, Status)
SELECT @subject_GE101, @demo_term, @program_ed, '2nd Year', 'DEMO-ED2A', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM SubjectOfferings WHERE SubjectId = @subject_GE101 AND AcademicTermId = @demo_term AND ProgramId = @program_ed AND YearLevel = '2nd Year');


-- 9. Schedule change requests in each review state


INSERT INTO ScheduleChangeRequests (ScheduleId, FacultyId, ChangeType, ProposedDays, ProposedStartTime, ProposedEndTime, ProposedRoom, Reason, Status, SubmittedAt, ReviewedAt)
SELECT @s01, @user_santos, 'Time/day change', 'Monday,Wednesday', '10:00:00', '11:00:00', 'DEMO-R101', '[DEMO] Request a later computing class to accommodate morning consultation.', 'Pending', DATE_SUB(NOW(), INTERVAL 1 DAY), NULL
WHERE NOT EXISTS (SELECT 1 FROM ScheduleChangeRequests WHERE FacultyId = @user_santos AND Reason = '[DEMO] Request a later computing class to accommodate morning consultation.');

INSERT INTO ScheduleChangeRequests (ScheduleId, FacultyId, ChangeType, ProposedDays, ProposedStartTime, ProposedEndTime, ProposedRoom, Reason, Status, SubmittedAt, ReviewedAt)
SELECT @s09, @user_reyes, 'Time/day change', 'Monday,Wednesday', '13:00:00', '14:00:00', 'DEMO-R101', '[DEMO] Approved afternoon mathematics assignment; the class already reflects this change.', 'Approved', DATE_SUB(NOW(), INTERVAL 3 DAY), DATE_SUB(NOW(), INTERVAL 2 HOUR)
WHERE NOT EXISTS (SELECT 1 FROM ScheduleChangeRequests WHERE FacultyId = @user_reyes AND Reason = '[DEMO] Approved afternoon mathematics assignment; the class already reflects this change.');

INSERT INTO ScheduleChangeRequests (ScheduleId, FacultyId, ChangeType, ProposedDays, ProposedStartTime, ProposedEndTime, ProposedRoom, Reason, Status, SubmittedAt, ReviewedAt)
SELECT @s11, @user_cruz, 'Room change', 'Tuesday,Thursday', '08:00:00', '09:00:00', 'DEMO-LAB1', '[DEMO] Rejected laboratory swap because the requested room is already occupied.', 'Rejected', DATE_SUB(NOW(), INTERVAL 2 DAY), DATE_SUB(NOW(), INTERVAL 2 HOUR)
WHERE NOT EXISTS (SELECT 1 FROM ScheduleChangeRequests WHERE FacultyId = @user_cruz AND Reason = '[DEMO] Rejected laboratory swap because the requested room is already occupied.');


-- 10. Overload requests (approved, pending and rejected)


INSERT INTO FacultyOverloadRequests (FacultyId, SubjectId, RequestedUnits, CurrentUnits, MaximumUnits, Reason, Status, SubmittedAt, ReviewedAt)
SELECT @user_santos, @subject_IT102, 3, 12, 12, '[DEMO] Approved three additional units to cover an extra programming class.', 'Approved', DATE_SUB(NOW(), INTERVAL 2 DAY), DATE_SUB(NOW(), INTERVAL 1 HOUR)
WHERE NOT EXISTS (SELECT 1 FROM FacultyOverloadRequests WHERE FacultyId = @user_santos AND Reason = '[DEMO] Approved three additional units to cover an extra programming class.');

INSERT INTO FacultyOverloadRequests (FacultyId, SubjectId, RequestedUnits, CurrentUnits, MaximumUnits, Reason, Status, SubmittedAt, ReviewedAt)
SELECT @user_reyes, @subject_IT201, 3, 15, 15, '[DEMO] Request three additional units for an object-oriented programming offering.', 'Pending', DATE_SUB(NOW(), INTERVAL 2 DAY), NULL
WHERE NOT EXISTS (SELECT 1 FROM FacultyOverloadRequests WHERE FacultyId = @user_reyes AND Reason = '[DEMO] Request three additional units for an object-oriented programming offering.');

INSERT INTO FacultyOverloadRequests (FacultyId, SubjectId, RequestedUnits, CurrentUnits, MaximumUnits, Reason, Status, SubmittedAt, ReviewedAt)
SELECT @user_garcia, @subject_GE101, 3, 9, 9, '[DEMO] Additional teaching load rejected to preserve consultation availability.', 'Rejected', DATE_SUB(NOW(), INTERVAL 2 DAY), DATE_SUB(NOW(), INTERVAL 1 HOUR)
WHERE NOT EXISTS (SELECT 1 FROM FacultyOverloadRequests WHERE FacultyId = @user_garcia AND Reason = '[DEMO] Additional teaching load rejected to preserve consultation availability.');


-- 11. System settings: insert missing keys only


INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'CurrentTerm', '1st Sem 2026-2027'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'CurrentTerm');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'TermStatus', 'Active'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'TermStatus');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'TermStart', '2026-08-03'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'TermStart');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'TermEnd', '2026-12-18'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'TermEnd');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'SlotLength', '60'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'SlotLength');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'DayStart', '08:00'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'DayStart');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'DayEnd', '21:30'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'DayEnd');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'ClassDays', 'Mon-Fri'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'ClassDays');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'BlockRoomConflicts', 'True'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'BlockRoomConflicts');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'BlockSectionConflicts', 'True'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'BlockSectionConflicts');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'BlockFacultyConflicts', 'True'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'BlockFacultyConflicts');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'FullTimeMaxUnits', '24'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'FullTimeMaxUnits');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'PartTimeMaxUnits', '18'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'PartTimeMaxUnits');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'OverloadCapUnits', '6'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'OverloadCapUnits');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'OverloadApproval', 'Required'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'OverloadApproval');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'SessionTimeoutMinutes', '30'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'SessionTimeoutMinutes');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'FailedLoginLimit', '5'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'FailedLoginLimit');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'MinimumPasswordLength', '8'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'MinimumPasswordLength');

INSERT INTO ApplicationSettings (SettingKey, SettingValue)
SELECT 'BackupSchedule', 'Manual'
WHERE NOT EXISTS (SELECT 1 FROM ApplicationSettings WHERE SettingKey = 'BackupSchedule');


-- 12. Demonstration audit trail


INSERT INTO AuditLogs (ActorUserId, Actor, Module, Details, Outcome, LoggedAt)
SELECT @user_admin, 'Demo System Administrator', 'User Management', '[DEMO] Created demo Registrar and Faculty accounts.', 'Success', DATE_SUB(NOW(), INTERVAL 8 HOUR)
WHERE NOT EXISTS (SELECT 1 FROM AuditLogs WHERE ActorUserId = @user_admin AND Details = '[DEMO] Created demo Registrar and Faculty accounts.');

INSERT INTO AuditLogs (ActorUserId, Actor, Module, Details, Outcome, LoggedAt)
SELECT @user_admin, 'Demo System Administrator', 'Department Management', '[DEMO] Configured three demonstration departments and programs.', 'Success', DATE_SUB(NOW(), INTERVAL 7 HOUR)
WHERE NOT EXISTS (SELECT 1 FROM AuditLogs WHERE ActorUserId = @user_admin AND Details = '[DEMO] Configured three demonstration departments and programs.');

INSERT INTO AuditLogs (ActorUserId, Actor, Module, Details, Outcome, LoggedAt)
SELECT @user_admin, 'Demo System Administrator', 'System Configuration', '[DEMO] Configured demo academic term and teaching load policies.', 'Success', DATE_SUB(NOW(), INTERVAL 6 HOUR)
WHERE NOT EXISTS (SELECT 1 FROM AuditLogs WHERE ActorUserId = @user_admin AND Details = '[DEMO] Configured demo academic term and teaching load policies.');

INSERT INTO AuditLogs (ActorUserId, Actor, Module, Details, Outcome, LoggedAt)
SELECT @user_registrar, 'Demo Registrar', 'Subject Offerings', '[DEMO] Created demonstration subject offerings and sections.', 'Success', DATE_SUB(NOW(), INTERVAL 5 HOUR)
WHERE NOT EXISTS (SELECT 1 FROM AuditLogs WHERE ActorUserId = @user_registrar AND Details = '[DEMO] Created demonstration subject offerings and sections.');

INSERT INTO AuditLogs (ActorUserId, Actor, Module, Details, Outcome, LoggedAt)
SELECT @user_registrar, 'Demo Registrar', 'Schedule Management', '[DEMO] Published fourteen demonstration schedules.', 'Success', DATE_SUB(NOW(), INTERVAL 4 HOUR)
WHERE NOT EXISTS (SELECT 1 FROM AuditLogs WHERE ActorUserId = @user_registrar AND Details = '[DEMO] Published fourteen demonstration schedules.');

INSERT INTO AuditLogs (ActorUserId, Actor, Module, Details, Outcome, LoggedAt)
SELECT @user_registrar, 'Demo Registrar', 'Conflict Monitoring', '[DEMO] Detected room, faculty and section overlaps in demo schedules.', 'Warning', DATE_SUB(NOW(), INTERVAL 3 HOUR)
WHERE NOT EXISTS (SELECT 1 FROM AuditLogs WHERE ActorUserId = @user_registrar AND Details = '[DEMO] Detected room, faculty and section overlaps in demo schedules.');

INSERT INTO AuditLogs (ActorUserId, Actor, Module, Details, Outcome, LoggedAt)
SELECT @user_registrar, 'Demo Registrar', 'Overload Management', '[DEMO] Approved Maria Santos for three additional teaching units.', 'Success', DATE_SUB(NOW(), INTERVAL 2 HOUR)
WHERE NOT EXISTS (SELECT 1 FROM AuditLogs WHERE ActorUserId = @user_registrar AND Details = '[DEMO] Approved Maria Santos for three additional teaching units.');

INSERT INTO AuditLogs (ActorUserId, Actor, Module, Details, Outcome, LoggedAt)
SELECT @user_santos, 'Maria Santos', 'Schedule Change Requests', '[DEMO] Submitted a demonstration request for a later class.', 'Pending', DATE_SUB(NOW(), INTERVAL 1 HOUR)
WHERE NOT EXISTS (SELECT 1 FROM AuditLogs WHERE ActorUserId = @user_santos AND Details = '[DEMO] Submitted a demonstration request for a later class.');


COMMIT;


-- Summary and demo logins (all passwords are Demo@123)


SELECT Username, TRIM(CONCAT_WS(' ', first_name, NULLIF(middle_name, ''), last_name)) AS FullName,
       CASE RoleId WHEN 1 THEN 'Admin' WHEN 2 THEN 'Registrar' ELSE 'Faculty' END AS Role, Status
FROM Users WHERE Username LIKE 'demo.%' ORDER BY RoleId, Username;

SELECT Status, COUNT(*) AS DemoSchedules FROM Schedules WHERE Section LIKE 'DEMO-%' AND AcademicTermId = @demo_term GROUP BY Status;
