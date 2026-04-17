using System.Collections.Generic;
using SunExpert.ExternalTrade.Domain.Customize;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeRepository
    {
        public List<ExtCustomerContactEmailCE> ExtCustomerContactEmail_L(int CctID)
        {
            return _DbContext.ExtCustomerContactEmail_L(CctID);
        }
    }
}
