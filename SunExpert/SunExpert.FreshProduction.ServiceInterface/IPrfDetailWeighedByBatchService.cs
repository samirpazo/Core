using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        PrfDetailWeighedByBatch PrfDetailWeighedByBatch_save(PrfDetailWeighedByBatch obj);

        DataTableAdapter PrfDetailWeighedByBatch_P(DataTableRequest dr);
    }
}
