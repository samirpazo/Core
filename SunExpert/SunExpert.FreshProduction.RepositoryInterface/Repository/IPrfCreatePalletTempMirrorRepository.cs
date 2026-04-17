using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    //interface IPrfCreatePalletTempMirrorRepository
    public partial interface IFreshProductionRepository
    {
        List<PrfCreatePalletTempMirrorListCE> PrfCreatePalletTempMirrorList(PrfCreatePalletTempMirrorListCE obj);
    }
}
