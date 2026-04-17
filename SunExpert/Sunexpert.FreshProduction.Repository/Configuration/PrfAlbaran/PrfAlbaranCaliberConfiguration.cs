using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    public sealed class PrfAlbaranCaliberConfiguration : EntityTypeConfiguration<PrfAlbaranCaliber>
    {

        public PrfAlbaranCaliberConfiguration() : this("dbo") { }
        public PrfAlbaranCaliberConfiguration(string schema)
        {
            ToTable("PrfAlbaranCaliber", schema);
            HasKey(x => x.ClbID);
            HasRequired(b => b.PrfAlbaran).WithMany(a => a.itemsCaliber).HasForeignKey(b => b.AlbID);
            Property(x => x.ClbQuantityKg).HasPrecision(14, 6);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfAlbaranCaliber_I")
                ).Update(u =>
                   u.HasName("dbo.PrfAlbaranCaliber_U")
                )
            );
        }
    }
}
