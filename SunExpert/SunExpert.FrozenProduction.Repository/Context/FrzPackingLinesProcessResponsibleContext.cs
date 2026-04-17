using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzPackingLinesProcessResponsibleCE> FrzPackingLinesProcessResponsible_L(FrzPackingLinesProcessResponsible obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzPackingLinesProcessResponsible_L"
            , SqlHelper.SqlParameter("PliID", obj.PliID)
               );

            return ObjContext.Translate<FrzPackingLinesProcessResponsibleCE>(reader).ToList();
        }
    }
}
