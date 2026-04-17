using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.ServiceInterface
{

    public partial interface IExternalTradeService
    {

        DataTableAdapter ExtTransport_P(DataTableRequest dt);

        ExtTransport ExtTransport_S(ExtTransport obj);

    }
}
