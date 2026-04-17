using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfTankDetailConfiguration : EntityTypeConfiguration<PrfTankDetail>
    {
        public PrfTankDetailConfiguration() : this("dbo") { }
        public PrfTankDetailConfiguration(string schema)
        {
            ToTable("PrfTankDetail", schema);
            HasKey(x => x.TndID);
            HasRequired(b => b.PrfTank).WithMany(a => a.itemsDetail).HasForeignKey(b => b.TnkID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfTankDetail_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfTankDetail_U")
                )
            );
        }
    }
}
