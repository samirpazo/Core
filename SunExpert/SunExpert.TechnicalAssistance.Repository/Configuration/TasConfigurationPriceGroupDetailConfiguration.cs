using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasConfigurationPriceGroupDetailConfiguration : EntityTypeConfiguration<TasConfigurationPriceGroupDetail>
    {

        public TasConfigurationPriceGroupDetailConfiguration() : this("dbo") { }

        public TasConfigurationPriceGroupDetailConfiguration(string schema)
        {
            ToTable("TasConfigurationPriceGroupDetailConfiguration", schema);
            HasKey(x => x.CpdID);
            Property(x => x.CpdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasConfigurationPriceGroupDetail_I")
                )
                .Update(u =>
                    u.HasName("dbo.TasConfigurationPriceGroupDetail_U")
                )
            );
        }

    }
}
