using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        #region Paginated
        public DataTableAdapter PrfWeighedParamConfig_P(DataTableRequest dt)
        {
            return _DbContext.PrfWeighedParamConfig_P(dt);
        }
        #endregion
    }
}
