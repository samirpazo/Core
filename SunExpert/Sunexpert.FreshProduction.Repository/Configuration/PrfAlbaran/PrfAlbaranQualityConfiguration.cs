using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    public sealed class PrfAlbaranQualityConfiguration : EntityTypeConfiguration<PrfAlbaranQuality>
    {
        public PrfAlbaranQualityConfiguration() : this("dbo") { }
        public PrfAlbaranQualityConfiguration(string schema)
        {
            ToTable("PrfAlbaranQuality", schema);
            HasKey(x => x.QltID);
            //HasRequired(b => b.PrfAlbaran).WithMany(a => a.itemsQuality).HasForeignKey(b => b.AlbID);

            //MapToStoredProcedures(x =>
            //    x.Insert(i =>
            //        i.HasName("dbo.PrfAlbaranQuality_I")
            //    ).Update(u =>
            //       u.HasName("dbo.PrfAlbaranQuality_U")
            //    )
            //);
        }

    }
}
