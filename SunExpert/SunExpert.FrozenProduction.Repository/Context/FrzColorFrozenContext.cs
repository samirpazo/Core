using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzColorFrozenCE> FrzColorFrozen_L(FrzColorFrozenCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzColorFrozen_L"
                , SqlHelper.SqlParameter("FfsID", dt.FfsID)
                );

            List<FrzColorFrozenCE> list = ObjContext.Translate<FrzColorFrozenCE>(reader).ToList();

            return list;
        }
    }
}
