using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public sealed class TasConfigurationPriseConfiguration : EntityTypeConfiguration<TasConfigurationPrise>
    {
        public TasConfigurationPriseConfiguration() : this("dbo") { }
        public TasConfigurationPriseConfiguration(string schema)
        {
            ToTable("TasConfigurationPrice", schema);
            HasKey(x => x.CfpID);
            Property(x => x.CfpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.CfpAmount).HasPrecision(18, 4);
            Property(x => x.CfpAmountDiscard).HasPrecision(18, 4);
            Property(x => x.CfpAmountBolillo).HasPrecision(18, 4);
            Property(x => x.CfpAmountDevolution).HasPrecision(18, 4);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x => x.Insert(i => i.HasName("TasConfigurationPrice_I")

            )

            .Update(u => u.HasName("TasConfigurationPrice_U")

            ));
        }
    }
}
