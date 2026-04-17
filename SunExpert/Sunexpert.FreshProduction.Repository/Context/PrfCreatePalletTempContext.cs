using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    // class PrfCreatePalletTemp Context
    public partial class FreshProductionContext
    {
        public List<PrfCreatePalletTempCE> PrfCreatePalletTemp_L(PrfCreatePalletTempFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "PrfCreatePalletTemp_L",
                SqlHelper.SqlParameter("prsID", obj.PrsID),
                SqlHelper.SqlParameter("IsRework", obj.IsRework)
                );

            List<PrfCreatePalletTempCE> list = ObjContext.Translate<PrfCreatePalletTempCE>(reader).ToList();
            return list;

        }
    }
}
