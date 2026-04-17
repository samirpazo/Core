using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfPresentationConfigConfiguration : EntityTypeConfiguration<PrfPresentationConfig>
    {
        public PrfPresentationConfigConfiguration() : this("dbo") { }

        public PrfPresentationConfigConfiguration(string schema)
        {
            ToTable("PrfPresentationConfig", schema);
            HasKey(x => x.PrcID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfPresentationConfig_I")
                 )

                .Update(u =>
                    u.HasName("dbo.PrfPresentationConfig_U")
                )
            );
        }

    }
}
