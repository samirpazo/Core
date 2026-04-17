using System.Collections.Generic;
using System.Linq;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.Framework.Sql;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeContext
    {
        public List<ExtCustomerContactEmailCE> ExtCustomerContactEmail_L(int CctID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "ExtCustomerContactEmail_L",
                    SqlHelper.SqlParameter("CctID", CctID)
            );

            List<ExtCustomerContactEmailCE> list = ObjContext.Translate<ExtCustomerContactEmailCE>(reader).ToList();

            return list;

        }
    }
}
