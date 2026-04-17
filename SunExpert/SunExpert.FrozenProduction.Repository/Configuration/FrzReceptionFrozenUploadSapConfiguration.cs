using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzReceptionFrozenUploadSapConfiguration : EntityTypeConfiguration<FrzReceptionFrozenUploadSap>
    {
        public FrzReceptionFrozenUploadSapConfiguration() : this("dbo") { }

        public FrzReceptionFrozenUploadSapConfiguration(string schem)
        {
            ToTable("FrzReceptionFrozenSap");
            HasKey(x => x.RfsID);            
            Property(x => x.RcfWeightGuide).HasPrecision(12, 4);
            Property(x => x.WbbNetWeight).HasPrecision(12, 4);
            Property(x => x.InfRefDifference).HasPrecision(12, 4);
            Property(x => x.TolWeiNetGuiToleranceAcceptedCalculate).HasPrecision(12, 4);
            Property(x => x.DisFavKgTotalDiscartPercentage).HasPrecision(12, 4);
            Property(x => x.DisFavKgFavorPercentage).HasPrecision(12, 4);
            Property(x => x.DisFavKgFavorCalculate).HasPrecision(12, 4);
            Property(x => x.DisFavKgDiscartUpdatePercentage).HasPrecision(12, 4);
            Property(x => x.DisFavKgDiscartUpdateCalculate).HasPrecision(12, 4);
            Property(x => x.InfSelWeightUpdate).HasPrecision(12, 4);
            Property(x => x.InfSelWeightWash).HasPrecision(12, 4);
            Property(x => x.InfSelDiscartFavor).HasPrecision(12, 4);
            Property(x => x.TolWeiDisSelToleranceAcceptedCalculate).HasPrecision(12, 4);
            Property(x => x.TolWeiDisSelDiferenceNoAcceptedPercentage).HasPrecision(12, 4);
            Property(x => x.TolWeiDisSelDiferenceNoAcceptedCalculate).HasPrecision(12, 4);
            Property(x => x.AfavKgafavorPercentage).HasPrecision(12, 4);
            Property(x => x.AfavKgafavorCalculate).HasPrecision(12, 4);
            Property(x => x.DisTotDifferenceNoAcceptedJoinDiscartNoAccepted).HasPrecision(12, 4);
            Property(x => x.DisTotWeightPay).HasPrecision(12, 4);

            Property(x => x.AcceptedToleranceInput).HasPrecision(12, 4);
            Property(x => x.AcceptedToleranceInputDiscart).HasPrecision(12, 4);
            Property(x => x.RfsWeigthNotSap).HasPrecision(12, 4);
            Property(x => x.AfavKgafavorPercentageInput).HasPrecision(12, 4);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzReceptionFrozenSap_I")
                )
            .Update(u =>
                u.HasName("FrzReceptionFrozenSap_U")
               )
            );
        }
    }
}
