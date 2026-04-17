using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfBrixColorCultiveConfiguration : EntityTypeConfiguration<PrfBrixColorCultive>
    {
        public PrfBrixColorCultiveConfiguration() : this("dbo") { }

        public PrfBrixColorCultiveConfiguration(string schema)
        {
            ToTable("PrfBrixColorCultive", schema);
            HasKey(x => x.BxcID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfBrixColorCultive_I"))

                .Update(u =>
                    u.HasName("dbo.PrfBrixColorCultive_U"))
            );
        }
    }
}
