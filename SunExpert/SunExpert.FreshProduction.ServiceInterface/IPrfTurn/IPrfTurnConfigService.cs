using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        #region Turn Config - Paginated
        DataTableAdapter PrfTurnConfig_P(DataTableRequest obj);
        #endregion

        #region Turn Config - Save
        PrfTurnConfig PrfTurnConfig_Save(PrfTurnConfig obj);
        #endregion

        #region Paginacion de Empaquetadores
        DataTableAdapter PrfPackers_P(DataTableRequest obj);
        #endregion
    }
}
