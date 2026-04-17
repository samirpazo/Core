using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        #region PrfWeighedParamConfig - Paginated
        DataTableAdapter PrfWeighedParamConfig_P(DataTableRequest dt);
        #endregion

    }
}
