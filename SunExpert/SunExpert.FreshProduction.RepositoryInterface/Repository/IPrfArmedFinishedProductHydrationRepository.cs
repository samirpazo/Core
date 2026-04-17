using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        #region Paginacion
        DataTableAdapter PrfArmedFinishedProductHydration_P(DataTableRequest dr);
        #endregion


    }
}
