using System.Data.Entity;
using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;
using SunExpert.Security.Repository.Configuration;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext : ContextDbContext
    {
        #region Constructor
        static SecurityContext()
        {
            Database.SetInitializer<SecurityContext>(null);
        }
        internal SecurityContext() : base() { }
        internal SecurityContext(string nameOrConnectionString) : base(nameOrConnectionString)
        {
        }
        #endregion

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Configurations.Add(new SecUserConfiguration());
            modelBuilder.Configurations.Add(new SecUserAuditConfiguration());
            modelBuilder.Configurations.Add(new SecOptionLevelConfiguration());
            modelBuilder.Configurations.Add(new SecOptionSpecialPermissionConfiguration());
            modelBuilder.Configurations.Add(new SecOptionTransactionConfiguration());
            modelBuilder.Configurations.Add(new SecOptionConfiguration());
            modelBuilder.Configurations.Add(new SecUserOptionLevelConfiguration());
            modelBuilder.Configurations.Add(new SecUserOptionAreaConfiguration());
            modelBuilder.Configurations.Add(new SecUserOptionTransactionConfiguration());
            modelBuilder.Configurations.Add(new SecUserOptionPayrollConfiguration());
            modelBuilder.Configurations.Add(new SecUserOptionSpecialPermissionConfiguration());
            modelBuilder.Configurations.Add(new SecUserOptionConfiguration());
            modelBuilder.Configurations.Add(new SecUserSAPConfiguration());
            modelBuilder.Configurations.Add(new SecSAPConfiguration());
            modelBuilder.Configurations.Add(new SecServiceControlConfiguration());
            modelBuilder.Configurations.Add(new SecConfigUserConfiguration());
            modelBuilder.Configurations.Add(new SecApprovalCircuitConfiguration());
            modelBuilder.Configurations.Add(new SecApprovalLevelsConfiguration());
            modelBuilder.Configurations.Add(new SecApprovalTermsConfiguration());
            modelBuilder.Configurations.Add(new SecApprovalTransactionConfiguration());
            modelBuilder.Configurations.Add(new SecApprovalTriggerConfiguration());
            modelBuilder.Configurations.Add(new SecDesktopNotificationConfiguration());
            modelBuilder.Configurations.Add(new HmnAgreementCriticalityConfiguration());
            modelBuilder.Configurations.Add(new SecUtilitiesRegistrationConfiguration());
            modelBuilder.Configurations.Add(new SecSignatureCircuitConfiguration());
            modelBuilder.Configurations.Add(new SecSignatureCircuitSignerConfiguration());
            modelBuilder.Configurations.Add(new SecSignatureCircuitDocumentConfiguration());
            modelBuilder.Conventions.Add(new FunctionsConvention<SecurityContext>("dbo"));
        }
        #endregion
    }
}
