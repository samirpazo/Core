using Sunexpert.FreshProduction.Domain.Entity;

namespace SunExpert.FreshProduction.ServiceInterface
{
    // class IPrfBrixDetailService
    public partial interface IFreshProductionService
    {
        PrfBrixDetail PrfBrixDetail_S(PrfBrixDetail brixDetail);
        PrfBrix PrfBrix_S(PrfBrix brix);
    }
}
