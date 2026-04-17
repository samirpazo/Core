using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    public sealed class PrfLayetteConfiguration : EntityTypeConfiguration<PrfLayette>
    {
        public PrfLayetteConfiguration() : this("dbo") { }

        public PrfLayetteConfiguration(string schema)
        {
            ToTable("PrfLayette", schema);
            HasKey(x => x.LytID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfLayette_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfLayette_U")
                )
            );

        }
    }
}
