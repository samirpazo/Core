using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzPackingLinesGroupCE> FrzPackingLinesGroup_L(FrzPackingLinesGroupCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzPackingLinesGroup_L"
               , SqlHelper.SqlParameter("PlpID", obj.PlpID)
               , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
               , SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)
               , SqlHelper.SqlParameter("PlpdateProcess", obj.PlpdateProcess)
               );

            return ObjContext.Translate<FrzPackingLinesGroupCE>(reader).ToList();
        }


        public int FrzPackingLinesGroupStatus_U(int PlgID, int PloID, int UsrCreateID, int UsrUpdateID)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzPackingLinesGroupStatus_U"
                    , SqlHelper.SqlParameter("PlgID", PlgID)
                    , SqlHelper.SqlParameter("PloID", PloID)
                    , SqlHelper.SqlParameter("UsrCreateID", UsrCreateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", UsrUpdateID)
                );


            return 0;
        }



    }
}
