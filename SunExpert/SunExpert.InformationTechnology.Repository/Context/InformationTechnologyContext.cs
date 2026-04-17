using System.Data.Entity;
using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;
using SunExpert.InformationTechnology.Repository.Configuration;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext : ContextDbContext
    {

        #region Constructor
        static InformationTechnologyContext()
        {
            Database.SetInitializer<InformationTechnologyContext>(null);
        }
        internal InformationTechnologyContext() : base() { }
        internal InformationTechnologyContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Conventions.Add(new FunctionsConvention<InformationTechnologyContext>("dbo"));

            modelBuilder.Configurations.Add(new IteEquipmentAssignmentConfiguration());
            modelBuilder.Configurations.Add(new TicTaskConfiguration());
            modelBuilder.Configurations.Add(new TicTaskProyectConfiguration());
            modelBuilder.Configurations.Add(new TicTaskProyectPermitConfiguration());
            modelBuilder.Configurations.Add(new TicLicenseConfiguration());
            modelBuilder.Configurations.Add(new TicComponentConfiguration());
            modelBuilder.Configurations.Add(new TicPhysicalItemConfiguration());
            modelBuilder.Configurations.Add(new TicBrandComponentConfiguration());
            //modelBuilder.Configurations.Add(new TicEquipmentAssignamentConfiguration());
            //modelBuilder.Configurations.Add(new TicEquipmentAssignamentDetailConfiguration());
            modelBuilder.Configurations.Add(new TicFileFolderConfiguration());
            modelBuilder.Configurations.Add(new TicFileFolderDetailConfiguration());
            modelBuilder.Configurations.Add(new TicFileFolderDetailPermissionsConfiguration());
            modelBuilder.Configurations.Add(new TicTaskProyectTargetConfiguration());
            modelBuilder.Configurations.Add(new TicTaskConditionConfiguration());
            modelBuilder.Configurations.Add(new TicTaskUsersConfiguration());
            modelBuilder.Configurations.Add(new TicEquipmentConfiguration());
            modelBuilder.Configurations.Add(new TicEquipmentCharacteristicConfiguration());
            modelBuilder.Configurations.Add(new TicEquipmentAssignamentNewConfiguration());
            modelBuilder.Configurations.Add(new TicEquipmentAssignamentNewDetailConfiguration());
            modelBuilder.Configurations.Add(new TicDevolutionConfiguration());
            modelBuilder.Configurations.Add(new TicEquipmentAccessoryConfiguration());
            modelBuilder.Configurations.Add(new TicEquipmentLicenseConfiguration());
            modelBuilder.Configurations.Add(new TicUnsubscribeConfiguration());
            modelBuilder.Configurations.Add(new TicRequirementsRequestConfiguration());
            modelBuilder.Configurations.Add(new TicLicenseHistoryConfiguration());
            modelBuilder.Configurations.Add(new TicAccessoryAssignmentHistoryConfiguration());
            modelBuilder.Configurations.Add(new TicSprintConfiguration());
            modelBuilder.Configurations.Add(new TicTaskFileConfiguration());
            //modelBuilder.Configurations.Add(new FrzTunnelMadurationConfiguration());
            
            modelBuilder.Configurations.Add(new TicEquipmentMaintenanceGroupConfiguration());
            modelBuilder.Configurations.Add(new TicEquipmentMaintenanceConfiguration());
            modelBuilder.Configurations.Add(new TicEquipmentMaintenanceDetailConfiguration());
            modelBuilder.Configurations.Add(new TicEquipmentMaintenanceReportConfiguration());
            modelBuilder.Configurations.Add(new TicEquipmentMaintenanceReportRAMConfiguration());
            modelBuilder.Configurations.Add(new TicEquipmentMaintenanceReportStorageConfiguration());
            modelBuilder.Configurations.Add(new TicEquipmentMaintenanceDetailReprogramConfiguration());
            modelBuilder.Configurations.Add(new TicEquipmentRentalConfiguration());
        }
        #endregion

    }
}
