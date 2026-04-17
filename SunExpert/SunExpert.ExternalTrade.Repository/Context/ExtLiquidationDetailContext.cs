using System.Collections.Generic;
using System.Linq;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.Framework.Sql;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeContext
    {
        public List<ExtLiquidationDetailCE> ExtLiquidationDetail_search(int ExlID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "ExtLiquidationDetail_s",
                SqlHelper.SqlParameter("@ExlID", ExlID)
                );

            List<ExtLiquidationDetailCE> list = ObjContext.Translate<ExtLiquidationDetailCE>(reader).ToList();

            return list;
        }
    }
}
