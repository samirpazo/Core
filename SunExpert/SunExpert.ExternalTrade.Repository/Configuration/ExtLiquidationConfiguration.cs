using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.Repository
{
    internal sealed class ExtLiquidationConfiguration : EntityTypeConfiguration<ExtLiquidation>
    {
        public ExtLiquidationConfiguration() : this("dbo") { }

        public ExtLiquidationConfiguration(string schema)
        {
            ToTable("ExtLiquidation", schema);
            HasKey(x => x.ExlID);
            Property(x => x.ExlID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                        i.HasName("dbo.ExtLiquidation_I")
                    )
                .Update(u =>
                        u.HasName("dbo.ExtLiquidation_U")
                    )
            );
        }
    }
}
