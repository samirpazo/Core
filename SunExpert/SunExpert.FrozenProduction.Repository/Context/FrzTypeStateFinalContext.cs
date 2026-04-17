using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzTypeStateFinalCE> FrzTypeStateFinal_List(FrzTypeStateFinal obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this,
                   "FrzTypeStateFinal_List",
                   SqlHelper.SqlParameter("DedID", obj.DedID),
                    SqlHelper.SqlParameter("Position", obj.Position)
               //SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
               );

            List<FrzTypeStateFinalCE> list = ObjContext.Translate<FrzTypeStateFinalCE>(reader).ToList();

            return list;
        }
    }
}
