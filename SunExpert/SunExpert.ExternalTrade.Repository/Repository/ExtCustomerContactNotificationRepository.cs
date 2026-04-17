using System.Collections.Generic;
using SunExpert.ExternalTrade.Domain.Customize;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeRepository
    {
        public List<ExtCustomerContactNotificationCE> ExtCustomerContactNotification_L(int CctID)
        {
            return _DbContext.ExtCustomerContactNotificationCE_L(CctID);
        }
    }
}
