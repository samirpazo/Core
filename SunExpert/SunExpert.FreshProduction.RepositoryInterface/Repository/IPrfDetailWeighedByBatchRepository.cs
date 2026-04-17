using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        DataTableAdapter PrfDetailWeighedByBatch_P(DataTableRequest dt);
    }
}
