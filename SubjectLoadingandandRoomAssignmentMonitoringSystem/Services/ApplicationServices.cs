using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    /// <summary>Central construction of account services; construction does not open database connections.</summary>
    public sealed class ApplicationServices
    {
        private readonly DbConnectionFactory factory;

        public ApplicationServices(DbConnectionFactory factory)
        {
            this.factory = factory ?? throw new ArgumentNullException(nameof(factory));
        }

        public static ApplicationServices CreateDefault()
        {
            return new ApplicationServices(DbConnectionFactory.Default);
        }

        public IAuthenticationService CreateAuthenticationService()
        {
            return CreateAuthenticationService(new UserRepository(factory));
        }

        public IAuthenticationService CreateAuthenticationService(IAuthenticationRepository repository)
        {
            return new AuthenticationService(repository, new Pbkdf2PasswordHasher(),
                new DatabaseSecurityPolicy(factory), CreateAuditWriter());
        }

        public IUserAdministrationService CreateUserAdministrationService()
        {
            return CreateUserAdministrationService(new UserRepository(factory));
        }

        public IUserAdministrationService CreateUserAdministrationService(IUserAdministrationRepository repository)
        {
            return new UserAdministrationService(repository, new Pbkdf2PasswordHasher(),
                new DatabaseSecurityPolicy(factory), CreateAuditWriter());
        }

        private IAuditWriter CreateAuditWriter()
        {
            return new BestEffortAuditWriter(new DatabaseAuditWriter(factory));
        }
    }
}
