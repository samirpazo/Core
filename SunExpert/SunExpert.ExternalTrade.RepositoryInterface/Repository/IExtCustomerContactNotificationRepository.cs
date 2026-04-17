using System.Collections.Generic;
using SunExpert.ExternalTrade.Domain.Customize;

namespace SunExpert.ExternalTrade.RepositoryInterface.Repository
{
        public partial interface IExternalTradeRepository
        {
            List<ExtCustomerContactNotificationCE> ExtCustomerContactNotification_L(int CctID);
        }
}
