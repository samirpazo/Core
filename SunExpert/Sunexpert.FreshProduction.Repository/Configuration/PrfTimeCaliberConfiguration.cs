using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfTimeCaliberConfiguration : EntityTypeConfiguration<PrfTimeCaliber>
    {
        public PrfTimeCaliberConfiguration() : this("dbo")
        {

        }

        public PrfTimeCaliberConfiguration(string schema)
        {
            ToTable("PrfTimeCaliber", schema);
            HasKey(x => x.TicID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.PrfTimeCaliber_I"))
                .Update(u => u.HasName("dbo.PrfTimeCaliber_U"))
            );
        }
    }
}
