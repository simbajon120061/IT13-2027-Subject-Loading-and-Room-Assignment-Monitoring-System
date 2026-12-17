-- Safe, data-preserving migration for existing MySQL databases.
-- Run once against the application database. Existing offering codes are
-- initialized from the catalog code; subsequent runs preserve populated values.
DROP PROCEDURE IF EXISTS MigrateSubjectOfferingCodes;
DELIMITER $$
CREATE PROCEDURE MigrateSubjectOfferingCodes()
BEGIN
    IF EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.TABLES
        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'SubjectOfferings'
    ) THEN
        IF NOT EXISTS (
            SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'SubjectOfferings'
              AND COLUMN_NAME = 'TermSubjectCode'
        ) THEN
            ALTER TABLE SubjectOfferings
                ADD COLUMN TermSubjectCode VARCHAR(30) NULL AFTER SubjectId;
        END IF;

        UPDATE SubjectOfferings o
        INNER JOIN Subjects s ON s.SubjectId = o.SubjectId
        SET o.TermSubjectCode = s.Code
        WHERE o.TermSubjectCode IS NULL OR TRIM(o.TermSubjectCode) = '';

        ALTER TABLE SubjectOfferings
            MODIFY COLUMN TermSubjectCode VARCHAR(30) NOT NULL DEFAULT '';
    END IF;
END$$
DELIMITER ;
CALL MigrateSubjectOfferingCodes();
DROP PROCEDURE MigrateSubjectOfferingCodes;
