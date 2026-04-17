using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration.PrfSamplesDamage
{
    internal sealed class PrfSampleQualityDamageDetailConfiguration : EntityTypeConfiguration<PrfSampleQualityDamageDetail>
    {
        public PrfSampleQualityDamageDetailConfiguration() : this("dbo") { }

        public PrfSampleQualityDamageDetailConfiguration(string schema)
        {
            ToTable("PrfSampleQualityDamageDetail", schema);
            HasKey(x => x.SqdID);
            Property(x => x.SqdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfSampleQualityDamageDetail_I")
                ).Update(i =>
                    i.HasName("dbo.PrfSampleQualityDamageDetail_U")
                )
            );
        }
    }
}
