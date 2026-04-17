using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    public sealed class PrfReceptionFreshDataUpdateConfiguration : EntityTypeConfiguration<PrfReceptionFreshDataUpdate>
    {
        public PrfReceptionFreshDataUpdateConfiguration() : this("dbo") { }
        public PrfReceptionFreshDataUpdateConfiguration(string schema)
        {
            ToTable("TasProducer", schema);
            HasKey(x => x.PrdID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfReceptionFreshDataUpdate_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfReceptionFreshDataUpdate_U")
                )
            );
        }
    }
}
