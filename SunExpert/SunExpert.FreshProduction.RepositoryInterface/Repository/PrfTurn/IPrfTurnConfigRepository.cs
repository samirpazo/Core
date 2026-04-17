using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        #region Turn Config - Paginated
        DataTableAdapter PrfTurnConfig_P(DataTableRequest obj);
        #endregion

        #region Paginacion de Empaquetadores
        DataTableAdapter PrfPackers_P(DataTableRequest obj);
        #endregion

    }
}
