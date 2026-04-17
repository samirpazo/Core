using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrIncidenceLiquidationConfiguration : EntityTypeConfiguration<PrfIncidenceLiquidation>
    {
        public PrIncidenceLiquidationConfiguration() : this("dbo") { }

        public PrIncidenceLiquidationConfiguration(string schema)
        {
            ToTable("PrIncidenceLiquidationConfiguration", schema);
            HasKey(x => x.InlID);
            Property(x => x.InlID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfIncidenceLiquidation_I")
                )
            .Update(u =>
                u.HasName("dbo.PrfIncidenceLiquidation_U")
               )
            );
        }
    }
}

