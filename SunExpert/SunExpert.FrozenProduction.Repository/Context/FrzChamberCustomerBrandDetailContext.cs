using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzChamberCustomerBrandDetailCE> FrzChamberCustomerBrandDetail_P(FrzChamberCustomerBrandDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzChamberCustomerBrandDetail_P"
               , SqlHelper.SqlParameter("CcbID", obj.CcbID)


               );

            return ObjContext.Translate<FrzChamberCustomerBrandDetailCE>(reader).ToList();
        }
    }
}
