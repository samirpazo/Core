using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfReceptionFreshGangConfiguration : EntityTypeConfiguration<PrfReceptionFreshGang>
    {
        public PrfReceptionFreshGangConfiguration() : this("dbo") { }
        public PrfReceptionFreshGangConfiguration(string schema)
        {
            ToTable("PrfReceptionFreshGang", schema);
            HasKey(x => x.RcfGngID);
            HasRequired(b => b.PrfReceptionFresh).WithMany(a => a.itemsGang).HasForeignKey(b => b.RcfID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfReceptionFreshGang_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfReceptionFreshGang_U")
                )
            );
        }
    }
}
