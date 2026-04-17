using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        #region Color - Paginated
        public DataTableAdapter PrfColor_P(DataTableRequest dt)
        {
            return _DbContext.PrfColor_P(dt);
        }
        #endregion
    }
}
