using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        #region Paginacion
        DataTableAdapter PrfArmedFinishedProductHydration_P(DataTableRequest dr);
        #endregion

        #region Guardar
        PrfArmedFinishedProductHydration PrfArmedFinishedProductHydration_Save(PrfArmedFinishedProductHydration obj);
        #endregion
    }
}
