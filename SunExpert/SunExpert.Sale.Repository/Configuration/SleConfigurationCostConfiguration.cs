using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Sale.Domain.Entity;

namespace SunExpert.Sale.Repository
{
    internal sealed class SleConfigurationCostConfiguration : EntityTypeConfiguration<SleConfigurationCost>
    {
        public SleConfigurationCostConfiguration() : this("dbo") { }
        public SleConfigurationCostConfiguration(string schema)
        {
            ToTable("SleConfigurationCost", schema);
            HasKey(x => x.CfcID);
            Property(x => x.CfcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.CfcCost).HasPrecision(13, 4);
            Property(x => x.CfcArtCode).HasMaxLength(32);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(
                    i => i.HasName("SleConfigurationCost_I")
                    )
                    .Update(u => u.HasName("SleConfigurationCost_U")
                    )
            );
        }
    }
}
