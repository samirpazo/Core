using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzDamageFrozenCE> FrzDamageFrozen_L(FrzDamageFrozenCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzDamageFrozen_L"
                , SqlHelper.SqlParameter("FfsID", dt.FfsID)
                );

            List<FrzDamageFrozenCE> list = ObjContext.Translate<FrzDamageFrozenCE>(reader).ToList();

            return list;
        }
    }
}
