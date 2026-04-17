using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        PrfLotDiscartBrix PrfLotDiscartBrix_S(PrfLotDiscartBrix obj);

        PrfLotDiscartBrixCE PrfLotDiscartBrix_L(int RcfID);

    }
}
