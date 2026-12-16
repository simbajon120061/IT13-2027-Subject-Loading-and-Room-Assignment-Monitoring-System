# Subject Loading and Room Assignment System

This document describes the current application structure and the main scheduling workflow. The application is a C# Windows Forms application using MySQL. `Database/README.md` contains database setup and seed instructions.

## Roles and workflow

- The administrator manages user accounts, departments, programs, academic terms, and audit logs.
- The registrar maintains subjects, offerings, sections, faculty assignments, rooms, schedules, conflicts, requests, and reports.
- Faculty view their published teaching load, class schedule, and assigned rooms, and can submit requests.

An administrator creates departments and programs. The registrar creates subjects and sections, then adds subject offerings for a term, program, year, and section. Schedules connect a subject and section to meeting days, times, a room, and optionally a faculty member. The application checks overlapping rooms, faculty, and sections, room capacity, and faculty load according to the configured rules.

The schedule screen checks conflicts when schedules change. The faculty portal currently displays only schedules marked `Published`. The registrar's Publish button has been removed, so newly created drafts cannot currently be published from that screen. This workflow needs a product decision before publishing can be restored or automated.

## Architecture

```mermaid
flowchart LR
    UI[WinForms controls and forms] --> Services[Application services]
    UI --> Data[Data repositories]
    Services --> Contracts[Repository and service interfaces]
    Data --> Contracts
    Data --> Database[(MySQL)]
    Services --> Models[Domain models]
    Data --> Models
```

The application uses `Models` for records and domain behavior, `Data` for MySQL access, `Services` for rules and service contracts, and `Controls` for presentation and user interaction. Some controls still create concrete repositories and coordinate business operations directly; the layers are not yet completely independent.

The sign-in flow demonstrates dependency inversion. `LoginForm` accepts `IAuthenticationService`. `AuthenticationService` receives an authentication repository, password hasher, security policy, and audit writer through interfaces. `ApplicationServices` constructs the production implementations. The authentication regression checks use substitutes.

`ScheduleRepository` accepts `IScheduleConflictChecker`, with `ScheduleConflictChecker` as the default implementation. The checker identifies overlaps and validates room capacity and faculty load. The repository still handles database transactions, settings, persistence, and some scheduling rules, so further separation is possible.

`User` is an abstract base class with `Admin`, `Registrar`, and `Faculty` implementations. `UserFactory` selects a subclass for a role. The role switch must be updated when a new role is added.

## Database relationships

```mermaid
erDiagram
    Departments ||--o{ Programs : contains
    Programs ||--o{ Majors : contains
    Departments ||--o{ Users : has
    Departments ||--o{ Subjects : owns
    Subjects ||--o{ SubjectOfferings : offered_as
    Programs ||--o{ SubjectOfferings : includes
    AcademicTerms ||--o{ SubjectOfferings : contains
    Subjects ||--o{ Schedules : scheduled_as
    AcademicTerms ||--o{ Schedules : contains
    Users o|--o{ Schedules : teaches
```

The schema defines foreign keys for the relationships shown above. `AcademicSections` stores a program code and name, and `Schedules` stores section and room names, rather than referencing those records by foreign key. Subject offerings store section codes in a text field. These choices limit referential integrity and should be considered when changing codes or extending the data model. See `Database/MySqlSchema.sql` for the authoritative schema.

## Verification

Build `SubjectLoadingandandRoomAssignmentMonitoringSystem.sln` with Visual Studio or MSBuild. Relevant checks in `Tests` include authentication, faculty availability, subject hours, department programs, academic terms, and schedule workflows. Database-backed scripts require a fresh disposable MySQL database named `slrams_test_...` through `SLRAMS_TEST_CONNECTION`; they must not target application data. Some UI checks create offscreen WinForms windows.

These checks do not replace a live demonstration of each role, each requested feature, and the UI at the presentation's screen size.
