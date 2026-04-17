using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    public sealed class PrfLayettePositionConfiguration : EntityTypeConfiguration<PrfLayettePosition>
    {

        public PrfLayettePositionConfiguration() : this("dbo") { }

        public PrfLayettePositionConfiguration(string schema)
        {
            ToTable("PrfLayetteDetailPosition", schema);
            HasKey(x => x.LypID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfLayettePosition_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfLayettePosition_U")
                )
            );

        }

    }
}
