USE SubjectLoadingDB;
GO

SELECT
    Username,
    RoleId,
    Status,
    LEN(PasswordHash) AS HashLength,
    CHARINDEX(':', PasswordHash) AS SeparatorPosition
FROM dbo.Users
WHERE Username IN ('registrar01', 'faculty01');