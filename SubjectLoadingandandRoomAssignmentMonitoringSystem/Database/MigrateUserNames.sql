-- Run once against an existing MySQL database before deploying the updated app.
-- The legacy full name is split into the first and final words. The old middle
-- name is not inferred; middle_name is left empty as requested.
ALTER TABLE Users
    ADD COLUMN first_name VARCHAR(75) NULL,
    ADD COLUMN middle_name VARCHAR(75) NOT NULL DEFAULT '',
    ADD COLUMN last_name VARCHAR(75) NULL;

UPDATE Users
SET first_name = SUBSTRING_INDEX(TRIM(FullName), ' ', 1),
    last_name = SUBSTRING_INDEX(TRIM(FullName), ' ', -1),
    middle_name = '';

ALTER TABLE Users
    MODIFY COLUMN first_name VARCHAR(75) NOT NULL,
    MODIFY COLUMN last_name VARCHAR(75) NOT NULL,
    DROP COLUMN FullName;
