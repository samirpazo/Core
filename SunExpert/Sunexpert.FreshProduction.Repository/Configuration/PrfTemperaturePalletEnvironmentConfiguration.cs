using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfTemperaturePalletEnvironmentConfiguration : EntityTypeConfiguration<PrfTemperaturePalletEnvironment>
    {
        public PrfTemperaturePalletEnvironmentConfiguration() : this("dbo") { }

        public PrfTemperaturePalletEnvironmentConfiguration(string schema)
        {
            ToTable("PrfCoolingChamberTempEnvironment", schema);
            HasKey(x => x.CoeID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfCoolingChamberTempEnvironment_I")
                )
            .Update(u =>
                u.HasName("dbo.PrfCoolingChamberTempEnvironment_U")
               )
            );
        }
    }
}
