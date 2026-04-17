using System.Data.Entity;
using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;
using SunExpert.Framework.DataUoWInterface;
using SunExpert.General.Repository.Configuration;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext : ContextDbContext, IUoWDev
    {
        #region Constructor
        static GeneralContext()
        {
            Database.SetInitializer<GeneralContext>(null);
        }
        internal GeneralContext() : base() { }
        internal GeneralContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Configurations.Add(new GenDefinitionConfiguration());
            modelBuilder.Configurations.Add(new GenDefinitionDetailConfiguration());
            modelBuilder.Configurations.Add(new GenDefinitionGroupConfiguration());
            modelBuilder.Configurations.Add(new GenDefinitionGroupDetailConfiguration());
            modelBuilder.Configurations.Add(new GenCampaignConfiguration());
            modelBuilder.Configurations.Add(new GenNumerationConfiguration());
            modelBuilder.Configurations.Add(new GenNumerationDocumentConfiguration());
            modelBuilder.Configurations.Add(new GenParameterConfiguration());
            modelBuilder.Configurations.Add(new GenPositionConfiguration());
            modelBuilder.Configurations.Add(new GenPositionFunctionConfiguration());
            modelBuilder.Configurations.Add(new GenPositionProfileConfiguration());
            modelBuilder.Configurations.Add(new GenPositionReportConfiguration());
            modelBuilder.Configurations.Add(new GenPositionWorkingConditionConfiguration());
            modelBuilder.Configurations.Add(new GenPositionBackgroundConfiguration());
            modelBuilder.Configurations.Add(new GenNaturalPersonDriverConfiguration());
            modelBuilder.Configurations.Add(new GenNaturalPersonConfiguration());
            modelBuilder.Configurations.Add(new GenJuridicPersonConfiguration());
            modelBuilder.Configurations.Add(new GenPersonConfiguration());
            modelBuilder.Configurations.Add(new GenPersonTelephoneConfiguration());
            modelBuilder.Configurations.Add(new GenPersonEmailConfiguration());
            modelBuilder.Configurations.Add(new GenPersonAddressConfiguration());
            modelBuilder.Configurations.Add(new GenPositionIndicatorConfiguration());
            modelBuilder.Configurations.Add(new GenAreaConfiguration());
            modelBuilder.Configurations.Add(new GenProfessionConfiguration());
            //  modelBuilder.Conventions.Add(new FunctionsConvention<GeneralContext>("dbo"));
            modelBuilder.Configurations.Add(new GenPropertySettingsConfiguration());
            modelBuilder.Configurations.Add(new GenSystemConfiguration());
            modelBuilder.Configurations.Add(new GenSystemComponentConfiguration());
            modelBuilder.Configurations.Add(new GenZoneCompanyConfiguration());
            modelBuilder.Configurations.Add(new GenWhatsAppConfiguration());
            modelBuilder.Configurations.Add(new GenPersonZonConfiguration());
            modelBuilder.Configurations.Add(new GenPositionObservationConfiguration());
            modelBuilder.Configurations.Add(new GenScrudConfiguration());

            modelBuilder.Configurations.Add(new GenPositionTrainingsConfiguration());
            modelBuilder.Configurations.Add(new GenCompanyConfiguration());
            modelBuilder.Configurations.Add(new GenCampaignAreaConfiguration());
            modelBuilder.Configurations.Add(new GenPositionFunctionRecordConfiguration());
            modelBuilder.Configurations.Add(new GenPositionReportRecordConfiguration());
            modelBuilder.Configurations.Add(new GenPositionIndicatorRecordConfiguration());
            modelBuilder.Configurations.Add(new GenPositionProfileRecordConfiguration());
            modelBuilder.Configurations.Add(new GenPersonVisitConfiguration());
            modelBuilder.Configurations.Add(new GenServiceResponsabilityConfiguration());
            modelBuilder.Configurations.Add(new GenParameterPermissionUserConfiguration());
            modelBuilder.Configurations.Add(new GenObjectAliasConfiguration());
            modelBuilder.Configurations.Add(new GenPushNotificationsCollaboratorConfiguration());
            modelBuilder.Conventions.Add(new FunctionsConvention<GeneralContext>("dbo"));
        }
        #endregion
    }
}
