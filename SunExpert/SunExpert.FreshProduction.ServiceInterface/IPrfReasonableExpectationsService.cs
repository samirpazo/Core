using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrfReasonableExpectations_P(DataTableRequest dtr);
        PrfReasonableExpectations PrfReasonableExpectations_S(PrfReasonableExpectations obj);
    }
}
