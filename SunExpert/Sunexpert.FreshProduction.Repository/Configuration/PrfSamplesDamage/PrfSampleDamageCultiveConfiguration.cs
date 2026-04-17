using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository.Configuration.PrfSamplesDamage
{
    internal sealed class PrfSampleDamageCultiveConfiguration : EntityTypeConfiguration<PrfSampleDamageCultive>
    {

        public PrfSampleDamageCultiveConfiguration() : this("dbo") { }

        public PrfSampleDamageCultiveConfiguration(string schema)
        {
            ToTable("PrfSampleDamageCultive", schema);
            HasKey(x => x.SdpID);
            Property(x => x.SdpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);

        }

    }
}
