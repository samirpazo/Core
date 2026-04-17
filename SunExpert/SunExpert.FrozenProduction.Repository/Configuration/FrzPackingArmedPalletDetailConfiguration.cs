using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzPackingArmedPalletDetailConfiguration : EntityTypeConfiguration<FrzPackingArmedPalletDetail>
    {
        public FrzPackingArmedPalletDetailConfiguration() : this("dbo") { }

        public FrzPackingArmedPalletDetailConfiguration(string schema)
        {
            ToTable("FrzPackingArmedPalletDetail", schema);
            HasKey(x => x.PadID);
            //Property(x => x.PadID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.armedPallet).WithMany(a => a.palletDetails).HasForeignKey(x => x.PapID);

            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzPackingArmedPalletDetail_I")
                 )

                .Update(u =>
                    u.HasName("FrzPackingArmedPalletDetail_U")
                )

            );
        }
    }
}
