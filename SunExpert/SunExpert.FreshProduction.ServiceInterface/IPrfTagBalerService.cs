using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        #region Paginación
        DataTableAdapter PrfTagBaler_P(DataTableRequest dtr);
        #endregion

        #region Guardar
        PrfTagBaler PrfTagBaler_Save(PrfTagBaler obj);
        #endregion

        #region Buscar por persona y presentación
        PrfTagBalerCE PrfTagBaler_Search(PrfTagBalerCE obj);
        #endregion
    }
}
