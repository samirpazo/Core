using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzExportPalletConfiguration : EntityTypeConfiguration<FrzExportPallet>
    {

        public FrzExportPalletConfiguration() : this("dbo") { }

        public FrzExportPalletConfiguration(string schema)
        {
            ToTable("FrzExportPallet", schema);
            HasKey(x => x.ExpID);
            Ignore(x => x.ExpDate);
            Ignore(x => x.ExpDateSAP);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.FrzExportPallet_I")
                )
            .Update(u =>
                u.HasName("dbo.FrzExportPallet_U")
               )
            );
        }

    }
}
