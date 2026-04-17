using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        FrzDistributionBoxesPalletsCE FrzDistributionBoxesPallets_I(FrzDistributionBoxesPalletsCE obj);
        List<FrzDistributionBoxesPalletsCE> FrzDistributionBoxesPallets_L(FrzDistributionBoxesPalletsCE obj);
        FrzDistributionBoxesPalletsCE FrzDistributionBoxesPallets_U(FrzDistributionBoxesPalletsCE obj);
        int FrzDistributionBoxesPallets_RDST(int CipID, int CipIDOrigin, int CountOfDivide, int NumberBoxes, decimal WeightNetBoxes, int UsrUpdateID, int UsrCreateID);
        int FrzDistributionBoxesPallets_EndProcess(int DbpID, int UsrUpdateID);


    }
}
