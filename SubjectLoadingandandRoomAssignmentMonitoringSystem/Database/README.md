# MySQL setup

The application uses MySqlConnector and reads its database connection from
`App.config`, under `connectionStrings` > `SubjectLoadingDB`.
MySQL Workbench is a client for the same MySQL server; the application connects
directly to that server.

## Connect your server

1. Open your MySQL Workbench connection and note its host, port and username.
2. In `App.config`, update `Server`, `Port`, `User ID` and `Password` to match.
   Replace `YOUR_MYSQL_PASSWORD` locally. Do not share or commit your password.
   XML requires `&` in a password to be written as `&amp;`, and `"` as `&quot;`.
   If the password contains a semicolon, surround the connection-string password
   value with `&quot;` so it is parsed as one value.
3. Keep `Database=SubjectLoadingDB`, or choose your own database name.
4. Build and run the application. Startup creates the database if it is missing,
   creates its tables, and seeds the three roles. It retains existing records.
   The first setup needs permission to create the database and tables. If your
   account cannot create databases, create the schema through an administrator
   first and give the application user access to it.
5. Refresh **SCHEMAS** in Workbench to see the database and its 16 tables.

You can also open `Database/MySqlSchema.sql` in Workbench and execute it manually
before running the app. Its default database is `SubjectLoadingDB`; change both
the `CREATE DATABASE` and `USE` statements if choosing another name.
The script supports MySQL 8.0.16 or later. The older SQL files under
`Documentation`, `Documentation (2)` and `SQLQuery2.sql` target SQL Server and
should not be run in Workbench.

When `Users` is empty, the existing account bootstrap creates:

- Username: `admin` (or email `admin@school.edu`)
- Password: `admin@123`

Change this initial password after signing in.
The schema alone contains no sample academic data. Create records through the
management pages, or load the optional demonstration seed described below.

## Demonstration data

Run `MySqlSchema.sql` first, then open `Database/DemoSeed.sql` in MySQL Workbench
and execute the entire file. If your database name differs from `SubjectLoadingDB`,
change the seed's `USE` statement. Restart the application after importing.
The seed is manual and is never imported automatically at startup.

All demo accounts use the application password **`Demo@123`**:

| Username | Role / demonstration |
| --- | --- |
| `demo.admin` | Admin: accounts, academic settings, audit logs and reports |
| `demo.registrar` | Registrar: offerings, sections, faculty loading, rooms and schedules |
| `demo.santos` | Faculty: five assignments, 15 units, approved overload above a 12-unit cap |
| `demo.reyes` | Faculty: pending overload request |
| `demo.cruz` | Faculty: rejected room change request |
| `demo.garcia` | Faculty: rejected overload request |
| `demo.lim` | Faculty: room availability and scheduling examples |
| `demo.mendoza` | Faculty: section conflict example |
| `demo.locked` | Locked account; demonstrate account unlocking through Admin |
| `demo.inactive` | Inactive account; demonstrate account activation through Admin |

These are application accounts, separate from the MySQL account in `App.config`.
Passwords are stored as hashes compatible with `PasswordHasher`; the existing
`admin` account is retained with its current password.

The seed creates 3 departments, 3 programs, 2 terms, 6 sections, 14 subjects,
16 offerings, 8 rooms (including one inactive room), 22 schedules, 3 schedule
change requests, 3 overload requests, 6 faculty load limits, 6 faculty contact
records and 8 sample audit entries. On a fresh demo database, the schedules
include 14 Published, 2 Draft and 6 Conflict records.

Use the Registrar's Conflict Monitoring page to demonstrate these three pairs:

- Room conflict: `DEMO-BA101` / `DEMO-BA1A` overlaps `DEMO-GE101` /
  `DEMO-ED2A` on Monday, 08:30-09:00, in `DEMO-R201`.
- Faculty conflict: Jose Reyes has `DEMO-IT102` / `DEMO-IT1B` and
  `DEMO-GE101` / `DEMO-ED2A` overlapping on Tuesday, 08:30-09:00.
- Section conflict: `DEMO-IT1A` has `DEMO-GE101` and `DEMO-IT103`
  overlapping on Tuesday, 13:30-14:00, with different faculty and rooms.

The request examples include Pending, Approved and Rejected states. Approved
examples already reflect their outcome in the schedule or faculty load limit.
The term dates are fixed for the AY 2026-2027 demonstration; audit and request
timestamps are relative to import time.

The script uses `DEMO-` codes and `demo.*` usernames and can be rerun without
adding duplicate demo records. It skips existing records, preserving their
passwords, review states and edits. It also preserves existing system settings
and an existing current academic term. Consequently, rerunning the script after
editing demo data does not reset the demonstration. The displayed counts and
conflicts may change as you use the system.

## Schema and behavior

| Area | Tables |
| --- | --- |
| Accounts | Roles, Users, Departments |
| Academic catalog | Programs, AcademicTerms, AcademicSections, Subjects, SubjectOfferings |
| Scheduling | Rooms, Schedules, FacultyLoadLimits |
| Faculty requests | ScheduleChangeRequests, FacultyOverloadRequests, FacultyProfilePreferences |
| System | ApplicationSettings, AuditLogs |

The schema includes identity columns, unique usernames and emails, foreign keys,
validation constraints and schedule indexes. Faculty loading uses `Schedules`
and `FacultyLoadLimits`, matching the current code. Rooms are referenced by
their unique name, also matching the current code. A room rename cascades to
schedules; assigned rooms cannot be deleted.

The embedded schema and Workbench script are the same file. Startup uses the
database named in `App.config`, even if it differs from the script's default.
This initializes a fresh MySQL database; it does not migrate records from an
existing SQL Server database or change incompatible pre-existing MySQL tables.

## Backups

Manual and scheduled backups now export `.sql` files using `mysqldump.exe`.
Set `MySqlDumpPath` in `App.config` to the installed executable, or use
`mysqldump.exe` if it is on PATH. The supplied path matches this computer's
MySQL Server 26.10 installation. Backups use the database and credentials from
the connection string. A failed backup does not replace an existing backup file.

To restore, open the backup SQL file in Workbench, check the destination database
named inside the file, then execute it. A backup restore replaces the tables in
that destination database.

Connection options: [MySqlConnector documentation](https://mysqlconnector.net/connection-options/).

## Integration verification

### Academic term switching

Academic Term Management provides separate **Edit** and **Switch** actions.
Creating a term suggests the current academic year and dates advanced by one
year; both remain editable. **Create and Switch Term** saves and activates the
new term in one transaction. Editing an inactive term leaves the active term alone.

The first switch into an empty term copies the previous term's active subject
offerings and meeting blocks. Copies receive new `OFF-...` and `CLS-...` IDs,
keep the catalog subject codes, days, times, sections, and rooms, and start as
drafts without faculty. Registrar Faculty Loading assigns those existing blocks
instead of inserting duplicate classes. All blocks for a subject and section are
assigned together; units count once per class. Faculty publication still requires
a faculty assignment.

Previous terms retain their records and assignments. Switching back restores that
term's view and does not copy schedules a second time. Schedule and offering lists
use the active term; `GetForTerm` supports explicit historical queries. On startup,
existing databases gain the term preparation marker and nullable faculty assignment
support. Legacy schedules without a term are attached to the original active term
when switching.

`Tests/RunAcademicTermRegression.ps1` exercises this behavior in a fresh disposable
`slrams_test_...` database using `SLRAMS_TEST_CONNECTION`. Its UI checks use invisible
offscreen forms, and it writes a preview image under `bin/Debug`.

### Automatic schedule checks and publication

Selecting a class through the Schedule page's Create action automatically checks
the active term and opens that class's section in the timetable. The assignment
picker shows only unassigned classes whose complete meeting times fit the chosen
faculty member's current schedule. Back-to-back classes remain available; a
collision in any meeting block hides the whole class. Faculty availability is
checked again when saving. Other conflicts, such as room or section overlaps,
are retained as conflict drafts and appear in Detected Conflicts and
on the Conflict page. Clear selections remain drafts until the Registrar publishes
them. Day filters do not hide section-wide issues from the publication checks.

Run Conflict Check rescans the active term without changing the selected section.
Publish Schedule revalidates every active class in that section, requires faculty
assignments, and publishes the whole section in one transaction. A rejected
publication leaves every class unchanged. Cancelled classes are excluded from
conflict scans. Short and full weekday names use the same overlap calculations.

`Tests/RunScheduleWorkflowRegression.ps1` verifies this workflow in a fresh
disposable `slrams_test_...` database with invisible offscreen forms.

`Tests/RunFacultyAvailabilityRegression.ps1` checks assignment-picker time
filtering without a database connection.

### General database checks

`Tests/MySqlIntegration.cs` exercises schema creation, authentication, account
validation, catalog records, settings, room protection and renames, scheduling,
requests, audit logs, backups and schema reruns. It requires an empty disposable
database whose name starts with `slrams_test_`. Never point it at application data.
Run `Tests/RunMySqlIntegration.ps1` with `SLRAMS_TEST_CONNECTION` set to that test
connection string. The script rebuilds the app, compiles the test executable,
and writes a separate test configuration under `bin/Debug`; it does not edit
`App.config`. It uses `MySqlDumpPath` from `App.config` for backup verification.
