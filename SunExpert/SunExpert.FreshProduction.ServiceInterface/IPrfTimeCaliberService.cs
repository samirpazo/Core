using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrfTimeCaliber_P(DataTableRequest dtr);

        PrfTimeCaliber PrfTimeCaliber_Save(PrfTimeCaliber entity);
    }
}
