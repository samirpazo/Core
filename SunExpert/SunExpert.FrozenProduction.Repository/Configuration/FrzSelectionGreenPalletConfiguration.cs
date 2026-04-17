using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public class FrzSelectionGreenPalletConfiguration : EntityTypeConfiguration<FrzSelectionGreenPallet>
    {
        public FrzSelectionGreenPalletConfiguration() : this("dbo") { }

        public FrzSelectionGreenPalletConfiguration(string schem)
        {
            ToTable("FrzSelectionGreenPallet");
            HasKey(x => x.FspID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzSelectionGreenPallet_I")
                )
            .Update(u =>
                u.HasName("FrzSelectionGreenPallet_U")
               )
            );
        }
    }
}
