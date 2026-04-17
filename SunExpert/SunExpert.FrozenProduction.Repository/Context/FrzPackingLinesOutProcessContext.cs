using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzPackingLinesOutProcessCE> FrzPackingLinesOutFree_L(FrzPackingLinesOutProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
            this
               , "FrzPackingLinesOutFree_L"
               , SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)
               , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
               );

            return ObjContext.Translate<FrzPackingLinesOutProcessCE>(reader).ToList();
        }


        /*public List<FrzPackingLinesOutProcessCE> FrzPackingLinesOutAll_L(FrzPackingLinesOutProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
            this
               , "FrzPackingLinesOutAll_L"
               );

            return ObjContext.Translate<FrzPackingLinesOutProcessCE>(reader).ToList();
        }*/




    }
}
