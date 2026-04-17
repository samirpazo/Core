using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzLotProductionSelectionPalletDefectConfiguration : EntityTypeConfiguration<FrzLotProductionSelectionPalletDefect>
    {

        public FrzLotProductionSelectionPalletDefectConfiguration() : this("dbo") { }

        public FrzLotProductionSelectionPalletDefectConfiguration(string schema)
        {
            ToTable("FrzLotProductionSelectionPalletDefect", schema);
            HasKey(x => x.LpdID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzLotProductionSelectionPalletDefect_I")
                )
                .Update(u =>
                    u.HasName("FrzLotProductionSelectionPalletDefect_U")
                )
            );
        }

    }
}
