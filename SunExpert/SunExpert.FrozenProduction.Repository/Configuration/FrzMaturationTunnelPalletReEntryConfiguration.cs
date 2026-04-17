using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzMaturationTunnelPalletReEntryConfiguration : EntityTypeConfiguration<FrzMaturationTunnelPalletReEntry>
    {

        public FrzMaturationTunnelPalletReEntryConfiguration() : this("dbo") { }


        public FrzMaturationTunnelPalletReEntryConfiguration(string schema)
        {
            ////ToTable("FrzMaturationTunnelPalletReEntry");
            ////HasKey(x => x.MprID);
            ////Ignore(x => x.SecCreate);
            ////Ignore(x => x.SecUpdate);
            ////Ignore(x => x.MptWeightOld);

            ////MapToStoredProcedures(x =>
            ////    x.Insert(i =>
            ////        i.HasName("FrzMaturationTunnelPalletReEntry_I")
            ////    )

            ////    .Update(u =>
            ////        u.HasName("FrzMaturationTunnelPalletReEntry_U")
            ////    )
            ////);
        }

    }
}
