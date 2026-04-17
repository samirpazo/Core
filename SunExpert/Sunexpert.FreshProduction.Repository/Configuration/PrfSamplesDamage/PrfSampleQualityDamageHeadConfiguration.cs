using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration.PrfSamplesDamage
{
    internal sealed class PrfSampleQualityDamageHeadConfiguration : EntityTypeConfiguration<PrfSampleQualityDamageHead>
    {
        public PrfSampleQualityDamageHeadConfiguration() : this("dbo") { }

        public PrfSampleQualityDamageHeadConfiguration(string schema)
        {
            ToTable("PrfSampleQualityDamageHead", schema);
            HasKey(x => x.SqhID);
            Property(x => x.SqhID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfSampleQualityDamageHead_I")
                ).Update(i =>
                    i.HasName("dbo.PrfSampleQualityDamageHead_U")
                )
            );
        }
    }
}
