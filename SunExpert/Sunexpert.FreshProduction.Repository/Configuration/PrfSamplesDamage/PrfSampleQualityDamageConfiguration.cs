using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository.Configuration.PrfSamplesDamage
{
    internal sealed class PrfSampleQualityDamageConfiguration : EntityTypeConfiguration<PrfSampleQualityDamage>
    {

        public PrfSampleQualityDamageConfiguration() : this("dbo") { }

        public PrfSampleQualityDamageConfiguration(string schema)
        {
            ToTable("PrfSampleQualityDamage", schema);
            HasKey(x => x.SddID);
            Property(x => x.SddID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //HasRequired(b => b.PrfSampleQualityDamageHead).WithMany(a => a.PrfSampleQualityDamage).HasForeignKey<int>(b => b.SqhID);
            HasRequired(b => b.PrfSampleQualityDamageHead).WithMany(a => a.PrfSampleQualityDamage).HasForeignKey(b => b.SqhID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);


            MapToStoredProcedures(x =>
                    x.Insert(i =>
                        i.HasName("dbo.PrfSampleQualityDamage_I")
                    ).Update(i =>
                        i.HasName("dbo.PrfSampleQualityDamage_U")
                    )
            );
        }

    }
}
