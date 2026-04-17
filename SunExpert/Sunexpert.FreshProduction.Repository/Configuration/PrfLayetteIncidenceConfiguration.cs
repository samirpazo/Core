using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfLayetteIncidenceConfiguration : EntityTypeConfiguration<PrfIncidence>
    {
        public PrfLayetteIncidenceConfiguration() : this("dbo") { }

        public PrfLayetteIncidenceConfiguration(string schema)
        {
            ToTable("PrfLayetteIncidence", schema);
            HasKey(x => x.LinID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfLayetteIncidence_I")
                )
            .Update(u =>
                u.HasName("dbo.PrfLayetteIncidence_U")
               )
            );
        }
    }
}
