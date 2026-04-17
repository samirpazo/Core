using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    //interface IPrfCreatePalletTemp Repository
    public partial interface IFreshProductionRepository
    {
        List<PrfCreatePalletTempCE> PrfCreatePalletTemp_L(PrfCreatePalletTempFilter obj);
    }
}
