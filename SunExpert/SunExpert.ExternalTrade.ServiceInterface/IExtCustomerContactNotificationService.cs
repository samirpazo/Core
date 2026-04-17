using System.Collections.Generic;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.ServiceInterface
{
    public partial interface IExternalTradeService
    {
        ExtCustomerContactNotification ExtCustomerContactNotification_S(ExtCustomerContactNotification obj);
        List<ExtCustomerContactNotificationCE> ExtCustomerContactNotification_L(int CctID);

    }
}
