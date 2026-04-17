using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        #region Paginación
        public DataTableAdapter PrfTagBaler_P(DataTableRequest dtr)
        {
            return _DbContext.PrfTagBaler_P(dtr);
        }
        #endregion


        #region Buscar por persona y presentación
        public PrfTagBalerCE PrfTagBaler_Search(PrfTagBalerCE obj)
        {
            return _DbContext.PrfTagBaler_Search(obj);
        }
        #endregion
    }
}
