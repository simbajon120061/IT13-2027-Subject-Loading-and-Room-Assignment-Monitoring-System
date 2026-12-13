using SubjectLoadingandandRoomAssignmentMonitoringSystem;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

// No database connections or visible windows. Run with RunAuthenticationRegression.ps1.
internal static class AuthenticationRegression
{
    private static int checks;

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        checks++;
        Console.WriteLine("PASS: " + message);
    }

    private static void ExpectValidation(Action action, string message)
    {
        bool rejected = false;
        try { action(); }
        catch (ValidationException) { rejected = true; }
        Check(rejected, message);
    }

    [STAThread]
    public static int Main()
    {
        try
        {
            SignInRules();
            AccountRules();
            PasswordCompatibility();
            FormSubstitution();
            Console.WriteLine("Completed " + checks + " checks without database access.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
        finally { Session.Clear(); }
    }

    private static void SignInRules()
    {
        var repository = new MemoryUsers();
        var passwords = new TestPasswords();
        var policy = new FixedPolicy { FailedLoginLimit = 3, MinimumPasswordLength = 8 };
        var audit = new RecordingAudit();
        IAuthenticationService service = new AuthenticationService(repository, passwords, policy, audit);
        string error;
        Check(service.Authenticate("", "secret", out error) == null && error == "Enter your username and password.", "Empty username keeps validation message");
        Check(service.Authenticate("name", "", out error) == null && repository.Lookups == 0, "Empty password does not access account storage");
        Check(service.Authenticate("unknown", "secret", out error) == null && error == "Invalid username or password.", "Unknown account is rejected");
        Check(audit.Outcomes.Last() == "Blocked", "Unknown account is audited");

        var user = NewFaculty();
        repository.Add(user);
        user.Status = UserStatus.Locked;
        Check(service.Authenticate(user.Username, "secret", out error) == null && error.Contains("locked"), "Locked account is rejected");
        user.Status = UserStatus.Inactive;
        Check(service.Authenticate(user.Username, "secret", out error) == null && error == "This account is inactive.", "Inactive account is rejected");
        Check(passwords.Verifications == 0, "Blocked accounts do not verify passwords");

        user.Status = UserStatus.Active;
        Check(service.Authenticate(user.Username, "wrong", out error) == null && user.FailedAttempts == 1, "Wrong password records a failed attempt");
        Check(error == "Invalid username or password.", "Wrong password keeps validation message");
        service.Authenticate(user.Username, "wrong", out error);
        service.Authenticate(user.Username, "wrong", out error);
        Check(user.Status == UserStatus.Locked && error == "Too many failed attempts. The account is now locked.", "Injected lockout limit is honored");

        user.Status = UserStatus.Active;
        Check(ReferenceEquals(service.Authenticate(user.Email, "secret", out error), user) && error == null, "Email login returns the account");
        Check(user.FailedAttempts == 0 && repository.LoginSuccesses == 1 && user.LastLogin.HasValue, "Successful login resets attempts and records login time");
        Check(audit.Outcomes.Last() == "Success", "Successful login is audited");

        service = new AuthenticationService(repository, passwords, policy, new BestEffortAuditWriter(new FailingAudit()));
        Check(service.Authenticate(user.Username, "secret", out error) != null, "Audit failure does not block sign-in");
        Check(service.Authenticate("unknown", "secret", out error) == null, "Audit failure does not bypass invalid credentials");

        repository.FailReads = true;
        bool propagated = false;
        try { service.Authenticate(user.Username, "secret", out error); }
        catch (InvalidOperationException) { propagated = true; }
        Check(propagated, "Storage failures remain failures rather than successful logins");
        repository.FailReads = false;

        // Narrow implementations need none of the CRUD or account-administration methods.
        service = new AuthenticationService(new AuthenticationOnlyStore(user), passwords, policy, audit);
        Check(service.Authenticate(user.Username, "secret", out error) == user, "Authentication accepts a repository with only sign-in operations");
    }

    private static void AccountRules()
    {
        var repository = new MemoryUsers();
        var passwords = new TestPasswords();
        var policy = new FixedPolicy { FailedLoginLimit = 5, MinimumPasswordLength = 8 };
        var audit = new RecordingAudit();
        IUserAdministrationService administration = new UserAdministrationService(repository, passwords, policy, audit);
        administration.EnsureDefaultAdmin();
        administration.EnsureDefaultAdmin();
        Check(repository.Users.Count == 1 && repository.Users[0].GetRole() == UserRole.Admin, "Default admin creation stays idempotent");
        Check(passwords.Verify("admin@123", repository.Users[0].PasswordHash), "Default admin password remains compatible");
        var user = NewFaculty();
        administration.CreateUser(user, "Teacher@123");
        Check(passwords.Verify("Teacher@123", user.PasswordHash), "New account password is hashed through the injected dependency");
        Check(administration.CountAll() == 2 && administration.Search(null, null, null).Count == 2, "Account count and search remain available");
        ExpectValidation(() => administration.CreateUser(NewFaculty(), "short"), "Minimum password length is enforced");
        policy.MinimumPasswordLength = 12;
        ExpectValidation(() => administration.CreateUser(NewFaculty(), "12345678901"), "Injected password policy is honored");
        policy.MinimumPasswordLength = 8;
        repository.DuplicateOnWrite = true;
        ExpectValidation(() => administration.CreateUser(NewFaculty(), "Teacher@123"), "Duplicate account becomes the existing validation error");
        ExpectValidation(() => administration.UpdateUser(user, "", 999), "Duplicate account updates become validation errors");
        repository.DuplicateOnWrite = false;

        string previousHash = user.PasswordHash;
        administration.UpdateUser(user, "", 999);
        Check(user.PasswordHash == previousHash, "Blank replacement password preserves existing password");
        administration.UpdateUser(user, "Changed@123", 999);
        Check(passwords.Verify("Changed@123", user.PasswordHash), "Account password changes remain supported");
        string temporary = administration.ResetPassword(user.UserId);
        Check(temporary.StartsWith("Temp@") && temporary.Length == 11 && passwords.Verify(temporary, user.PasswordHash), "Password reset returns the temporary password and stores its hash");
        administration.SetStatus(user.UserId, UserStatus.Inactive);
        Check(user.Status == UserStatus.Inactive, "Account status updates remain supported");
        ExpectValidation(() => administration.DeleteUser(user.UserId, user.UserId), "Self-deletion remains blocked");
        ExpectValidation(() => administration.UpdateUser(user, "", user.UserId), "Self-deactivation or demotion remains blocked");
        administration.DeleteUser(user.UserId, 999);
        Check(repository.GetById(user.UserId) == null, "Another account can still be deleted");

        var authentication = new AuthenticationService(repository, passwords, policy, audit);
        var facade = new UserManager(authentication, administration);
        string error;
        Check(facade.Authenticate("admin", "admin@123", out error) != null && facade.CountAll() == 1, "UserManager compatibility facade delegates to both services");

        var services = new ApplicationServices(new DbConnectionFactory("Server=127.0.0.1;Database=unused;User ID=unused;Connection Timeout=1"));
        Check(services.CreateAuthenticationService() != null && services.CreateUserAdministrationService() != null, "Production service construction does not connect to the database");
    }

    private static void PasswordCompatibility()
    {
        IPasswordHasher passwords = new Pbkdf2PasswordHasher();
        string oldHash = PasswordHasher.Hash("Existing@123");
        Check(passwords.Verify("Existing@123", oldHash), "Existing PBKDF2 hashes verify through the new interface");
        Check(!passwords.Verify("wrong", oldHash), "PBKDF2 rejects an incorrect password");
        Check(PasswordHasher.Verify("New@12345", passwords.Hash("New@12345")), "New hashes remain readable by existing code");
    }

    private static void FormSubstitution()
    {
        Session.Clear();
        var fake = new SubstituteAuthentication();
        using (var form = new LoginForm(fake))
        {
            ControlField<TextBox>(form, "txtUsername").Text = "  DEMO.USER  ";
            ControlField<TextBox>(form, "txtPassword").Text = "secret";
            ClickLogin(form);
            Check(fake.Username == "demo.user" && fake.Password == "secret", "Login form preserves username normalization");
            Check(form.AuthenticatedUser == null && form.DialogResult != DialogResult.OK, "Rejected login leaves the form open");
            Check(ControlField<TextBox>(form, "txtPassword").Text == "" && ControlField<Label>(form, "lblError").Text == "Test rejection", "Rejected login clears password and shows service error");
            var show = ControlField<CheckBox>(form, "cbShowHide");
            show.Checked = true;
            Check(!ControlField<TextBox>(form, "txtPassword").UseSystemPasswordChar, "Show-password checkbox still works");
        }

        fake.Result = NewFaculty();
        using (var form = new LoginForm(fake))
        {
            ControlField<TextBox>(form, "txtUsername").Text = "demo.user";
            ControlField<TextBox>(form, "txtPassword").Text = "secret";
            ClickLogin(form);
            Check(form.DialogResult == DialogResult.OK && form.AuthenticatedUser == fake.Result, "Substitute authentication can complete sign-in without a database");
            Check(!Session.IsLoggedIn, "Login form leaves application session ownership to the caller");
            Session.CurrentUser = form.AuthenticatedUser;
            Check(Session.IsLoggedIn, "Application can establish the session before opening MainForm");
        }
        using (var designerForm = new LoginForm())
            Check(designerForm.AcceptButton != null && designerForm.AuthenticatedUser == null, "Designer constructor needs no database configuration");
    }

    private static T ControlField<T>(LoginForm form, string name)
    {
        return (T)typeof(LoginForm).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(form);
    }

    private static void ClickLogin(LoginForm form)
    {
        typeof(LoginForm).GetMethod("btnLogin_Click", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(form, new object[] { null, EventArgs.Empty });
    }

    private static User NewFaculty()
    {
        return new Faculty { Username = "teacher", FullName = "Test Teacher", Email = "teacher@example.test", PasswordHash = "hash:secret", Status = UserStatus.Active };
    }

    private sealed class FixedPolicy : ISecurityPolicy
    {
        public int FailedLoginLimit { get; set; }
        public int MinimumPasswordLength { get; set; }
    }

    private sealed class TestPasswords : IPasswordHasher
    {
        public int Verifications;
        public string Hash(string password) { return "hash:" + password; }
        public bool Verify(string password, string storedHash) { Verifications++; return storedHash == Hash(password); }
    }

    private sealed class RecordingAudit : IAuditWriter
    {
        public readonly List<string> Outcomes = new List<string>();
        public void Write(int? actorId, string actor, string module, string details, string outcome) { Outcomes.Add(outcome); }
    }

    private sealed class FailingAudit : IAuditWriter
    {
        public void Write(int? actorId, string actor, string module, string details, string outcome) { throw new InvalidOperationException("Audit store unavailable"); }
    }

    private sealed class SubstituteAuthentication : IAuthenticationService
    {
        public User Result;
        public string Username;
        public string Password;
        public User Authenticate(string username, string password, out string error)
        {
            Username = username;
            Password = password;
            error = Result == null ? "Test rejection" : null;
            return Result;
        }
    }

    private sealed class AuthenticationOnlyStore : IAuthenticationRepository
    {
        private readonly User user;
        public AuthenticationOnlyStore(User user) { this.user = user; }
        public User GetByUsername(string username) { return user; }
        public void RecordLoginSuccess(int id) { }
        public int RecordFailedAttempt(int id) { return 1; }
        public void SetStatus(int id, UserStatus status) { user.Status = status; }
    }

    private sealed class MemoryUsers : IUserRepository
    {
        public readonly List<User> Users = new List<User>();
        public int Lookups;
        public int LoginSuccesses;
        public bool FailReads;
        public bool DuplicateOnWrite;
        public User GetByUsername(string username)
        {
            Lookups++;
            if (FailReads) throw new InvalidOperationException("Account store unavailable");
            return Users.FirstOrDefault(user => user.Username == username || user.Email == username);
        }
        public User GetById(int id) { return Users.FirstOrDefault(user => user.UserId == id); }
        public List<User> GetAll() { return Users.ToList(); }
        public int Add(User user)
        {
            if (DuplicateOnWrite) throw new DuplicateUserException(null);
            user.UserId = Users.Count + 1;
            Users.Add(user);
            return user.UserId;
        }
        public bool Update(User user) { if (DuplicateOnWrite) throw new DuplicateUserException(null); return true; }
        public bool Delete(int id) { return Users.RemoveAll(user => user.UserId == id) > 0; }
        public List<User> Search(string keyword, UserRole? role, UserStatus? status) { return Users.ToList(); }
        public void UpdatePassword(int id, string hash) { GetById(id).PasswordHash = hash; }
        public void SetStatus(int id, UserStatus status) { GetById(id).Status = status; }
        public int RecordFailedAttempt(int id) { return ++GetById(id).FailedAttempts; }
        public void RecordLoginSuccess(int id) { LoginSuccesses++; GetById(id).FailedAttempts = 0; }
    }
}
