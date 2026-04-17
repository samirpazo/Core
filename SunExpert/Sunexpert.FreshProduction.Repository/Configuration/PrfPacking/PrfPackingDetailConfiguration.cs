using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfPackingDetailConfiguration : EntityTypeConfiguration<PrfPackingDetail>
    {

        public PrfPackingDetailConfiguration() : this("dbo") { }
        public PrfPackingDetailConfiguration(string schema)
        {
            ToTable("PrfPalletDetail", schema);
            HasKey(x => x.PldID);
            HasRequired(b => b.PrfPacking).WithMany(a => a.itemsDetail).HasForeignKey(b => b.PltID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfPackingDetail_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfPackingDetail_U")
                )
            );
        }
    }
}
