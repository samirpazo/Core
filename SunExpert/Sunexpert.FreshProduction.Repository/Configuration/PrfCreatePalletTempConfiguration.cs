using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfCreatePalletTempConfiguration : EntityTypeConfiguration<PrfCreatePalletTemp>
    {
        public PrfCreatePalletTempConfiguration() : this("dbo") { }

        public PrfCreatePalletTempConfiguration(string schema)
        {
            ToTable("PrfCreatePalletTemp", schema);
            HasKey(x => x.CptID);


            MapToStoredProcedures(x =>
            x.Insert(i => i.HasName("dbo.PrfCreatePalletTemp_I"))
            .Update(u => u.HasName("dbo.PrfCreatePalletTemp_U"))
            );
        }
    }
}
