using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfLotProdSupplyPalletConfiguration : EntityTypeConfiguration<PrfLotProdSupplyPallet>
    {
        public PrfLotProdSupplyPalletConfiguration() : this("dbo") { }
        public PrfLotProdSupplyPalletConfiguration(string schema)
        {
            ToTable("PrfLotProdSupplyPallet", schema);
            HasKey(x => x.LppID);

            Ignore(x => x.LlpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfLotProdSupplyPallet_I")
                ).Update(U => U.HasName("dbo.PrfLotProdSupplyPallet_U"))
            );
        }
    }
}
