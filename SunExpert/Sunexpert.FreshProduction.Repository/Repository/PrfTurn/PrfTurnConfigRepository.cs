using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        #region Turn Config - Paginated
        public DataTableAdapter PrfTurnConfig_P(DataTableRequest dt)
        {
            return _DbContext.PrfTurnConfig_P(dt);
        }
        #endregion

        #region Paginacion Empaquetadores
        public DataTableAdapter PrfPackers_P(DataTableRequest dt)
        {
            return _DbContext.PrfPackers_P(dt);
        }
        #endregion
    }
}
