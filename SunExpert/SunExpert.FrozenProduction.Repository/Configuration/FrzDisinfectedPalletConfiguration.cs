using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzDisinfectedPalletConfiguration : EntityTypeConfiguration<FrzDisinfectedPallet>
    {

        public FrzDisinfectedPalletConfiguration() : this("dbo") { }

        public FrzDisinfectedPalletConfiguration(string schema)
        {
            ToTable("FrzDisinfectedPallet");
            HasKey(x => x.DspID);
            Property(x => x.DspOtherDisinfectant).HasMaxLength(128);
            Property(x => x.DspInitialConcentration).HasPrecision(14, 4);
            Property(x => x.DspRepowering).HasPrecision(14, 4);
            Property(x => x.DspFinalConcentration).HasPrecision(14, 4);
            Property(x => x.DspDiveTime).HasPrecision(14, 4);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzDisinfectedPallet_I")
                )
            .Update(u =>
                u.HasName("FrzDisinfectedPallet_U")
               )
            );
        }
    }
}
