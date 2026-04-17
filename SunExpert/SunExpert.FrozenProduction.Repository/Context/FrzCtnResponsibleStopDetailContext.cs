using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzCtnResponsibleStopDetailCE> FrzCtnResponsibleStopDetail_P(FrzCtnResponsibleStopDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnResponsibleStopDetail_P"
               , SqlHelper.SqlParameter("CrpID", obj.CrpID)


               );

            return ObjContext.Translate<FrzCtnResponsibleStopDetailCE>(reader).ToList();
        }
    }
}
