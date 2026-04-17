using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;

namespace SunExpert.FreshProduction.ServiceInterface
{
    //interface IPrfCreatePalletTempService
    public partial interface IFreshProductionService
    {
        List<PrfCreatePalletTempCE> PrfCreatePalletTemp_L(PrfCreatePalletTempFilter obj);

        PrfCreatePalletTemp PrfCreatePalletTemp_S(PrfCreatePalletTemp palletTemp);
    }
}
