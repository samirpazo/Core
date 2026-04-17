using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public int FrzCtnMangosHours_I(FrzCtnMangosHoursCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnMangosHours_I"

                    , SqlHelper.SqlParameter("ClpID", obj.ClpID)
                    , SqlHelper.SqlParameter("CttID", obj.CttID)
                    , SqlHelper.SqlParameter("TrnID", obj.TrnID)
                    , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                    , SqlHelper.SqlParameter("PdgID", obj.PdgID)
                    , SqlHelper.SqlParameter("CmhNumbersMangoInitial", obj.CmhNumbersMangoInitial)
                    , SqlHelper.SqlParameter("CmhNumbersMangoUltimate", obj.CmhNumbersMangoUltimate)
                    , SqlHelper.SqlParameter("CmhJabaMango", obj.CmhJabaMango)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );


            return 0;
        }


        public int FrzCtnMangosHours_U(FrzCtnMangosHoursCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnMangosHours_U"

                    , SqlHelper.SqlParameter("CmhID", obj.CmhID)
                    , SqlHelper.SqlParameter("CmhJabaMango", obj.CmhJabaMango)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );


            return 0;
        }

        public List<FrzCtnMangosHoursCE> FrzCtnMangosHours_P(FrzCtnMangosHoursCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnMangosHours_P"
               , SqlHelper.SqlParameter("PdgID", obj.PdgID)
               , SqlHelper.SqlParameter("TrnID", obj.TrnID)
               );

            return ObjContext.Translate<FrzCtnMangosHoursCE>(reader).ToList();
        }



    }
}
