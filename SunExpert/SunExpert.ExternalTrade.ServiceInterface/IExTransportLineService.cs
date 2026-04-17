using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.ServiceInterface
{
    public partial interface IExternalTradeService
    {

        DataTableAdapter ExtTransportLine_P(DataTableRequest dt);

        ExtTransportLine ExtTransportLine_S(ExtTransportLine obj);

    }
}
