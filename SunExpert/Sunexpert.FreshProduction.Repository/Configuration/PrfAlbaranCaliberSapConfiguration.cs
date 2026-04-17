using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    public sealed class PrfAlbaranCaliberSapConfiguration : EntityTypeConfiguration<PrfAlbaranCaliberSap>
    {
        public PrfAlbaranCaliberSapConfiguration() : this("dbo") { }
        public PrfAlbaranCaliberSapConfiguration(string schema)
        {
            ToTable("PrfAlbaranCaliberSap", schema);
            HasKey(x => x.ClsID);
            HasRequired(b => b.PrfAlbaransap).WithMany(a => a.itemsCaliber).HasForeignKey(b => b.AlsID);
            Property(x => x.ClsQuantityKg).HasPrecision(14, 6);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfAlbaranCaliberSap_I")
                ).Update(u =>
                   u.HasName("dbo.PrfAlbaranCaliberSap_U")
                )
            );
        }
    }
}
