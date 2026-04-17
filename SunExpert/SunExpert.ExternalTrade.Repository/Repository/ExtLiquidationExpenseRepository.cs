using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeRepository
    {
        public DataTableAdapter ExtLiquidationExpense_P(DataTableRequest dt)
        {
            return _DbContext.ExtLiquidationExpense_P(dt);
        }
    }
}
