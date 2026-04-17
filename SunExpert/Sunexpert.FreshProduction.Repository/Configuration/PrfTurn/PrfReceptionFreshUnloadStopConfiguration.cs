using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfReceptionFreshUnloadStopConfiguration : EntityTypeConfiguration<PrfReceptionFreshUnloadStop>
    {
        public PrfReceptionFreshUnloadStopConfiguration() : this("dbo") { }

        public PrfReceptionFreshUnloadStopConfiguration(string schema)
        {
            ToTable("PrfReceptionFreshStop", schema);
            HasKey(x => x.RfsID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfReceptionFreshUnloadStop_I")
                )
            .Update(u =>
                u.HasName("dbo.PrfReceptionFreshUnloadStop_U")
               )

            );
        }
    }
}
