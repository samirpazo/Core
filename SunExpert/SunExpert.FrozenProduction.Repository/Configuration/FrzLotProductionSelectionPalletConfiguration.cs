using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzLotProductionSelectionPalletConfiguration : EntityTypeConfiguration<FrzLotProductionSelectionPallet>
    {
        public FrzLotProductionSelectionPalletConfiguration() : this("dbo") { }

        public FrzLotProductionSelectionPalletConfiguration(string schema)
        {
            ToTable("FrzLotProductionSelectionPallet", schema);
            HasKey(x => x.LpsID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.LpsDate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.FrzLotProductionSelectionPallet_I")
                )
            .Update(u =>
                u.HasName("dbo.FrzLotProductionSelectionPallet_U")
               )
            );
        }
    }
}
