using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfCreatePalletTempMirrorConfiguration : EntityTypeConfiguration<PrfFsmaChange>
    {

        public PrfCreatePalletTempMirrorConfiguration() : this("dbo")
        {

        }

        public PrfCreatePalletTempMirrorConfiguration(string schema)
        {
            ToTable("PrfFsmaChange", schema);
            HasKey(x => x.PtmID);

            MapToStoredProcedures(x =>
            x.Insert(i => i.HasName("dbo.PrfFsmaChange_I"))
            .Update(u => u.HasName("dbo.PrfFsmaChange_U"))
            );
        }
    }
}
