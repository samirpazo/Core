using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeRepository
    {
        public DataTableAdapter ExtLiquidation_P(DataTableRequest dt)
        {
            return _DbContext.ExtLiquidation_P(dt);
        }
    }
}
