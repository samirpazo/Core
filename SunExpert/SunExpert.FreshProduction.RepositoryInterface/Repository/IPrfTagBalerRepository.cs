using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        #region Paginación
        DataTableAdapter PrfTagBaler_P(DataTableRequest dtr);
        #endregion

        #region Buscar por persona y presentación
        PrfTagBalerCE PrfTagBaler_Search(PrfTagBalerCE obj);
        #endregion
    }
}
