using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfReceptionFreshOrdersConfiguration: EntityTypeConfiguration<PrfOrdersProjection>
    {
        public PrfReceptionFreshOrdersConfiguration() : this("dbo") { }
        public PrfReceptionFreshOrdersConfiguration(string schema)
        {
            ToTable("TasOrderProjection", schema);
            HasKey(x => x.OrpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasOrderProjection_I")
                )
                .Update(u =>
                    u.HasName("dbo.TasOrderProjection_U")
                )
            );
        }
    }
}
