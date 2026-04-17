using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzMaturationTunnelPalletConfiguration : EntityTypeConfiguration<FrzMaturationTunnelEntryPallet>
    {
        public FrzMaturationTunnelPalletConfiguration() : this("dbo") { }


        public FrzMaturationTunnelPalletConfiguration(string schema)
        {
            ToTable("FrzMaturationTunnelPallet", schema);
            HasKey(x => x.MtpID);


            //Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);
            //Ignore(x => x.MtpDateBegin);
            //Ignore(x => x.MtpDateEnd);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzMaturationTunnelPallet_I")
                )

                .Update(u =>
                    u.HasName("dbo.FrzMaturationTunnelPallet_U")
                )
            );
        }
    }
}
