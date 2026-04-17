using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzProductionGroupDetailCE> FrzProductionGroupDetailByID_L(FrzProductionGroupDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzProductionGroupDetailByID_L"
               , SqlHelper.SqlParameter("PdgID", obj.PdgID)
               //, SqlHelper.SqlParameter("DateProcess", obj.DateProcess)
               //, SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)
               , SqlHelper.SqlParameter("TrnID", obj.TrnID)
               , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)

               );

            return ObjContext.Translate<FrzProductionGroupDetailCE>(reader).ToList();
        }



        public int FrzCtnAssignTypeRoll_UPD(FrzProductionGroupDetailCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnAssignTypeRoll_UPD"

                    , SqlHelper.SqlParameter("PgdID", obj.PgdID)
                    , SqlHelper.SqlParameter("TypeRoll", obj.TypeRoll)
                    , SqlHelper.SqlParameter("ClpID", obj.ClpID)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                    , SqlHelper.SqlParameter("TrnID", obj.TrnID)

                );


            return 0;
        }
    }
}
