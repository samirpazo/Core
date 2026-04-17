using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeRepository
    {

        public DataTableAdapter ExtTransport_P(DataTableRequest dt)
        {
            return _DbContext.ExtTransport_P(dt);
        }

    }
}
