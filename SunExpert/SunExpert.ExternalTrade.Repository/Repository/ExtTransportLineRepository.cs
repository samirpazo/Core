using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeRepository
    {

        public DataTableAdapter ExtTransportLine_P(DataTableRequest dt)
        {
            return _DbContext.ExtTransportLine_P(dt);
        }

    }
}
