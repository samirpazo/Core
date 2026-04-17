using System.Collections.Generic;
using SunExpert.ExternalTrade.Domain.Customize;

namespace SunExpert.ExternalTrade.ServiceInterface
{
    public partial interface IExternalTradeService
    {
        List<ExtLiquidationDetailCE> ExtLiquidationDetail_search(int ExlID);
    }
}
