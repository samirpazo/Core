using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzDistributionBoxesPalletsCE FrzDistributionBoxesPallets_I(FrzDistributionBoxesPalletsCE obj);
        List<FrzDistributionBoxesPalletsCE> FrzDistributionBoxesPallets_L(FrzDistributionBoxesPalletsCE obj);
        FrzDistributionBoxesPalletsCE FrzDistributionBoxesPallets_U(FrzDistributionBoxesPalletsCE obj);
        int FrzDistributionBoxesPallets_RDST(FrzDistributionBoxesPalletsCE obj);
        int FrzDistributionBoxesPallets_EndProcess(FrzDistributionBoxesPalletsCE obj);






    }
}
