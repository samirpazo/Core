using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public DataTableAdapter PrfTurnStop_P(DataTableRequest obj)
        {
            return _DbContext.PrfTurnStop_P(obj);
        }

    }
}
