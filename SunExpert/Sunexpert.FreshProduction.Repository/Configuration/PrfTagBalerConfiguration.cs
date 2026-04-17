using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfTagBalerConfiguration : EntityTypeConfiguration<PrfTagBaler>
    {
        public PrfTagBalerConfiguration() : this("dbo") { }

        public PrfTagBalerConfiguration(string schema)
        {
            ToTable("PrfTagBaler", schema);
            HasKey(x => x.TbrID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("PrfTagBaler_I")
                )
            );
        }
    }
}
