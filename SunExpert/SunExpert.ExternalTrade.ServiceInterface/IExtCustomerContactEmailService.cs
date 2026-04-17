using System.Collections.Generic;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.ServiceInterface
{
    public partial interface IExternalTradeService
    {
        ExtCustomerContactEmail ExtCustomerContactEmail_S(ExtCustomerContactEmail obj);

        List<ExtCustomerContactEmailCE> ExtCustomerContactEmail_L(int CctID);

    }
}
