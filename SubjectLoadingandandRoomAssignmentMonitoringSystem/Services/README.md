# Login and account services

The login and account-management services have separate responsibilities and injectable dependencies.
The remaining scheduling and reporting modules are outside this refactor.

## Runtime flow

1. `Program.cs` initializes the database and uses `ApplicationServices` to construct the production services.
2. `LoginForm` receives an `IAuthenticationService`. It reads input, displays errors, and returns `AuthenticatedUser` on success.
3. `AuthenticationService` checks credentials, account status, and the configured lockout limit through injected dependencies.
4. `Program.cs` sets `Session.CurrentUser` before opening `MainForm`. Logout and role-based navigation keep using the existing session.

The parameterless `LoginForm` constructor supports the WinForms designer without reading configuration or connecting to MySQL.
Runtime callers should use `new LoginForm(authenticationService)`.

## Responsibilities and contracts

| Component | Responsibility |
| --- | --- |
| `IAuthenticationService` / `AuthenticationService` | Sign-in rules only |
| `IUserAdministrationService` / `UserAdministrationService` | Account creation, changes, resets, and administration safeguards |
| `IAuthenticationRepository` | Only the account operations required by sign-in |
| `IUserAdministrationRepository` | Account administration persistence operations |
| `IUserRepository` | Combines both persistence contracts for existing repositories and callers |
| `IPasswordHasher` / `Pbkdf2PasswordHasher` | Existing PBKDF2 password format; delegates to the unchanged `PasswordHasher` |
| `ISecurityPolicy` / `DatabaseSecurityPolicy` | Configured password length and failed-login limit |
| `IAuditWriter` / `DatabaseAuditWriter` | Audit persistence |
| `BestEffortAuditWriter` | Prevents audit-store failures from interrupting authentication or account recovery |
| `ApplicationServices` | Constructs and connects concrete production dependencies |
| `UserManager` | Compatibility facade forwarding its existing methods to the two services |

SQL duplicate-key errors are translated into `DuplicateUserException` by `UserRepository`.
Account administration then exposes the same `ValidationException` message as before.
The service rules do not depend on MySQL exception types.

## SOLID decisions

- **Single Responsibility:** UI, sign-in, account administration, password hashing, settings, auditing, and dependency construction are separated.
- **Open/Closed:** Alternative authentication services, repositories, password implementations, security policies, and audit writers can be supplied through interfaces.
- **Liskov Substitution:** The regression checks exercise the service and form with substitute implementations using the same contracts. Invalid credentials return `null` with an error; storage failures remain exceptions.
- **Interface Segregation:** The login form sees only authentication, and authentication storage does not require account CRUD operations. The administration screen uses its own service contract.
- **Dependency Inversion:** The core services receive abstractions through constructors. Production wiring lives in `ApplicationServices`; the legacy `UserManager(IUserRepository)` constructor delegates its wiring there for compatibility.

## Regression checks

From the project directory:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tests/RunAuthenticationRegression.ps1
```

The execution-policy option applies only to that PowerShell process. The runner builds the application,
compiles the regression executable with the installed .NET Framework compiler, and runs the checks without
database access or visible application windows. It needs no additional test packages.

`Tests/RunMySqlIntegration.ps1` remains available for full database integration checks using a separate,
empty disposable test database as documented in `Database/README.md`.
