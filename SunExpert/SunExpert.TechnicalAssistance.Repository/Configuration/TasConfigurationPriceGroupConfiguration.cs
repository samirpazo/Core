using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasConfigurationPriceGroupConfiguration : EntityTypeConfiguration<TasConfigurationPriceGroup>
    {
        public TasConfigurationPriceGroupConfiguration() : this("dbo") { }

        public TasConfigurationPriceGroupConfiguration(string schema)
        {
            ToTable("TasConfigurationPriceGroup", schema);
            HasKey(x => x.CpgID);
            Property(x => x.CpgID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasConfigurationPriceGroup_I")
                )
                .Update(u =>
                    u.HasName("dbo.TasConfigurationPriceGroup_U")
                )
            );
        }
    }
}
