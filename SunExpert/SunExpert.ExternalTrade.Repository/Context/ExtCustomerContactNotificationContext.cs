using System.Collections.Generic;
using System.Linq;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.Framework.Sql;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeContext
    {
        public List<ExtCustomerContactNotificationCE> ExtCustomerContactNotificationCE_L(int CctID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "ExtCustomerContactNotification_L",
                    SqlHelper.SqlParameter("CctID", CctID)
            );

            List<ExtCustomerContactNotificationCE> list = ObjContext.Translate<ExtCustomerContactNotificationCE>(reader).ToList();

            return list;

        }
    }
}
