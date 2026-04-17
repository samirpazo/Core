using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzCtnLinesProcessResponsibleDetailCE> FrzCtnLinesProcessResponsible_L(FrzCtnLinesProcessResponsibleDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnLinesProcessResponsible_L"
               , SqlHelper.SqlParameter("ClpID", obj.ClpID)
               );

            return ObjContext.Translate<FrzCtnLinesProcessResponsibleDetailCE>(reader).ToList();
        }
    }
}
