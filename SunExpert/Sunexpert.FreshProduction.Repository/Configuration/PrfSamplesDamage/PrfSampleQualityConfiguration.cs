using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository.Configuration.PrfSamplesDamage
{
    internal sealed class PrfSampleQualityConfiguration : EntityTypeConfiguration<PrfSampleQuality>
    {

        public PrfSampleQualityConfiguration() : this("dbo") { }

        public PrfSampleQualityConfiguration(string schema)
        {
            ToTable("PrfSampleQuality", schema);
            HasKey(x => x.SquID);
            Property(x => x.SquID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            //  Ignore(x => x.SecUpdate);

            /*    MapToStoredProcedures(x =>
                    x.Insert(i =>
                        i.HasName("dbo.PrfSampleQuality_I")
                    ).Update(i =>
                        i.HasName("dbo.PrfSampleQuality_U")
                    )
                );*/
        }

    }
}
