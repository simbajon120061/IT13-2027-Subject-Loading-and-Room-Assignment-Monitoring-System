-- Run this once in SQL Server (SSMS or Visual Studio > View > SQL Server Object Explorer > New Query)
IF DB_ID('SubjectLoadingDB') IS NULL CREATE DATABASE SubjectLoadingDB;
GO
USE SubjectLoadingDB;
GO
CREATE TABLE Roles (
    RoleId   INT          NOT NULL PRIMARY KEY,
    RoleName NVARCHAR(20) NOT NULL UNIQUE
);
INSERT INTO Roles (RoleId, RoleName) VALUES (1, 'Admin'), (2, 'Registrar'), (3, 'Faculty');

CREATE TABLE Departments (
    DepartmentId INT IDENTITY(1,1) PRIMARY KEY,
    Code         NVARCHAR(20)  NOT NULL UNIQUE,
    Name         NVARCHAR(100) NOT NULL
);
INSERT INTO Departments (Code, Name) VALUES
    ('CCS', 'CCS'), ('COE', 'COE'), ('CBA', 'CBA'), ('CAS', 'CAS'),
    ('ITO', 'IT Office'), ('REG', 'Registrar''s Office');

CREATE TABLE Users (
    UserId         INT IDENTITY(1,1) PRIMARY KEY,
    Username       NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash   NVARCHAR(200) NOT NULL,
    FullName       NVARCHAR(100) NOT NULL,
    Email          NVARCHAR(100) NOT NULL UNIQUE,
    RoleId         INT NOT NULL REFERENCES Roles(RoleId),
    DepartmentId   INT NULL REFERENCES Departments(DepartmentId),
    Status         NVARCHAR(10) NOT NULL DEFAULT 'Active'
                   CHECK (Status IN ('Active', 'Inactive', 'Locked')),
    FailedAttempts INT NOT NULL DEFAULT 0,
    LastLogin      DATETIME NULL,
    CreatedAt      DATETIME NOT NULL DEFAULT GETDATE()
);
﻿
