using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfLotProdCalibratedSupplyConfiguration : EntityTypeConfiguration<PrfLotProdCalibratedSupply>
    {

        public PrfLotProdCalibratedSupplyConfiguration() : this("dbo") { }
        public PrfLotProdCalibratedSupplyConfiguration(string schema)
        {
            ToTable("PrfLotProdCalibratedSupply", schema);
            HasKey(x => x.LcsID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfLotProdCalibratedSupply_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfLotProdCalibratedSupply_U")
                )
            );
        }
    }
}
