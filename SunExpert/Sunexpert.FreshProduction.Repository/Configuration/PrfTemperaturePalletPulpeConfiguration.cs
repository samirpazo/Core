using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfTemperaturePalletPulpeConfiguration : EntityTypeConfiguration<PrfTemperaturePalletPulpe>
    {
        public PrfTemperaturePalletPulpeConfiguration() : this("dbo") { }

        public PrfTemperaturePalletPulpeConfiguration(string schema)
        {
            ToTable("PrfCoolingChamberTempPulpe", schema);
            HasKey(x => x.CodID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfCoolingChamberTempPulpe_I")
                )
            .Update(u =>
                u.HasName("dbo.PrfCoolingChamberTempPulpe_U")
               )
            );
        }
    }
}
