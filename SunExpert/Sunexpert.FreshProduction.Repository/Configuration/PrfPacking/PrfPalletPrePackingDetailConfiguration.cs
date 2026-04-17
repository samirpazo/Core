using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfPalletPrePackingDetailConfiguration : EntityTypeConfiguration<PrfPalletPrePackingDetail>
    {
        public PrfPalletPrePackingDetailConfiguration() : this("dbo") { }
        public PrfPalletPrePackingDetailConfiguration(string schema)
        {
            ToTable("PrfPalletPrePackingDetail", schema);
            HasKey(x => x.PppID);
            HasRequired(b => b.PrfPalletPrePacking).WithMany(a => a.itemsDetail).HasForeignKey(b => b.PckID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfPackingShipmentDetail_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfPackingShipmentDetail_U")
                )
            );
        }
    }
}
