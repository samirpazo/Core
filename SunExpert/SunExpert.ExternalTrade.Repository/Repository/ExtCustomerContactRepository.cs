using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeRepository
    {
        public DataTableAdapter ExtCustomerContact_P(DataTableRequest dtr)
        {
            return _DbContext.ExtCustomerContact_P(dtr);
        }
    }
}
