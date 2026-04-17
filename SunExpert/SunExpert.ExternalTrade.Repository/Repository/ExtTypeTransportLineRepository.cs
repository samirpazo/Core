using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeRepository
    {

        public DataTableAdapter ExtTypeTransportLine_P(DataTableRequest dt)
        {
            return _DbContext.ExtTypeTransportLine_P(dt);
        }

    }
}
