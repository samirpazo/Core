using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.ServiceInterface
{
    public partial interface IExternalTradeService
    {

        DataTableAdapter ExtTypeTransportLine_P(DataTableRequest dt);

        ExtTypeTransportLine ExtTypeTransportLine_S(ExtTypeTransportLine obj);

    }
}
