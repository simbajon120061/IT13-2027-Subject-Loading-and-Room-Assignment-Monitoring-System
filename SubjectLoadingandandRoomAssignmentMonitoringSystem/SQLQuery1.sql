SELECT
    u.Username,
    u.FullName,
    u.RoleId,
    r.RoleName,
    u.Status
FROM dbo.Users u
LEFT JOIN dbo.Roles r ON u.RoleId = r.RoleId
WHERE u.Username IN ('registrar01', 'faculty01');