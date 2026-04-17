using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public class FrzPackingArmedPalletConfiguration : EntityTypeConfiguration<FrzPackingArmedPallet>
    {
        public FrzPackingArmedPalletConfiguration() : this("dbo") { }

        public FrzPackingArmedPalletConfiguration(string shema)
        {
            ToTable("FrzPackingArmedPallet", shema);
            HasKey(x => x.PapID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzPackingArmedPallet_I")
                )
            .Update(u => u.HasName("FrzPackingArmedPallet_U"))
            );
        }
    }
}
