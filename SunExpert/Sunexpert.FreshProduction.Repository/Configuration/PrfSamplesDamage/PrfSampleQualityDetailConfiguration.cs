using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository.Configuration.PrfSamplesDamage
{
    internal sealed class PrfSampleQualityDetailConfiguration : EntityTypeConfiguration<PrfSampleQualityDetail>
    {

        public PrfSampleQualityDetailConfiguration() : this("dbo") { }

        public PrfSampleQualityDetailConfiguration(string schema)
        {
            ToTable("PrfSampleQualityDetail", schema);
            HasKey(x => x.SqdID);
            Property(x => x.SqdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.PrfSampleQuality).WithMany(a => a.PrfSampleQualityDetail).HasForeignKey<int>(b => b.SquID);
            Ignore(x => x.SecCreate);
            //    Ignore(x => x.SecUpdate);

            /*  MapToStoredProcedures(x =>
                 x.Insert(i =>
                     i.HasName("dbo.PrfSampleQualityDetail_I")
                 ).Update(i =>
                     i.HasName("dbo.PrfSampleQualityDetail_U")
                 )
             );*/
        }

    }
}
