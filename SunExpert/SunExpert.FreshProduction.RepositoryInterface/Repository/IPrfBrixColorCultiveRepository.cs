using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        #region Color - Paginated
        DataTableAdapter PrfColor_P(DataTableRequest obj);
        #endregion
    }
}
