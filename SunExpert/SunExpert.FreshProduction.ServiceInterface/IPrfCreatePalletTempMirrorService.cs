using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;

namespace SunExpert.FreshProduction.ServiceInterface
{
    //interface IPrfCreatePalletTempMirrorService
    public partial interface IFreshProductionService
    {
        PrfFsmaChange prfCreatePalletTempMirror_S(PrfFsmaChange obj);

        List<PrfCreatePalletTempMirrorListCE> PrfCreatePalletTempMirrorList(PrfCreatePalletTempMirrorListCE obj);
    }
}
