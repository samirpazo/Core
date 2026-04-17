using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzBrixFrozenCE> FrzBrixFrozen_L(FrzBrixFrozenCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzBrixFrozen_L"
                , SqlHelper.SqlParameter("FfsID", dt.FfsID)
                );

            List<FrzBrixFrozenCE> list = ObjContext.Translate<FrzBrixFrozenCE>(reader).ToList();

            return list;
        }
    }
}
