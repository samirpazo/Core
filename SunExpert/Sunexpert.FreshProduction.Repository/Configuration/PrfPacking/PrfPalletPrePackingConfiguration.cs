using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfPalletPrePackingConfiguration : EntityTypeConfiguration<PrfPalletPrePacking>
    {

        public PrfPalletPrePackingConfiguration() : this("dbo") { }
        public PrfPalletPrePackingConfiguration(string schema)
        {
            ToTable("PrfPalletPrePacking", schema);
            HasKey(x => x.PckID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfPackingShipment_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfPackingShipment_U")
                )
            );
        }
    }
}
