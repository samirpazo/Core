using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    public sealed class PrfArmedFinishedProductHydrationConfiguration : EntityTypeConfiguration<PrfArmedFinishedProductHydration>
    {
        public PrfArmedFinishedProductHydrationConfiguration() : this("dbo") { }
        public PrfArmedFinishedProductHydrationConfiguration(string schema)
        {
            ToTable("PrfArmedFinishedProdcutHydration", schema);
            HasKey(x => x.FphID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfArmedFinishedProductHydration_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfArmedFinishedProductHydration_U")
                )
            );
        }
    }
}
