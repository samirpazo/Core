using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzMaturityFrozenCE> FrzMaturityFrozen_L(FrzMaturityFrozenCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzMaturityFrozen_L"
                , SqlHelper.SqlParameter("FfsID", dt.FfsID)
                );

            List<FrzMaturityFrozenCE> list = ObjContext.Translate<FrzMaturityFrozenCE>(reader).ToList();

            return list;
        }
    }
}
