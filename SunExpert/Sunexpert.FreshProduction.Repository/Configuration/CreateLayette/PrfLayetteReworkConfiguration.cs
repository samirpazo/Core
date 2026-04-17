using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    public sealed class PrfLayetteReworkConfiguration : EntityTypeConfiguration<PrfLayetteRework>
    {
        public PrfLayetteReworkConfiguration() : this("dbo") { }

        public PrfLayetteReworkConfiguration(string schema)
        {
            ToTable("PrfLayetteRework", schema);
            HasKey(x => x.RwkID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfLayetteRework_I")
                )
            );

        }
    }
}
