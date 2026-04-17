using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public int FrzCtnSendKgLinesProcess_Save(FrzCtnSendKgLinesProcessCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnSendKgLinesProcess_I"


                    , SqlHelper.SqlParameter("ClpIDNew", obj.ClpIDNew)
                    , SqlHelper.SqlParameter("ClpID", obj.ClpID)
                    , SqlHelper.SqlParameter("UsrID", obj.UsrID)
                    , SqlHelper.SqlParameter("AverageWeightJabaN", obj.AverageWeightJabaN)
                    , SqlHelper.SqlParameter("PchID", obj.PchID)
                    , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                    , SqlHelper.SqlParameter("LpcQuantityJaba", obj.LpcQuantityJaba)
                    , SqlHelper.SqlParameter("DtbI", obj.DtbID)

                );


            return 0;
        }

        public int FrzCtnSendKgLinesProcess_U(FrzCtnSendKgLinesProcessCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnSendKgLinesProcess_U"

                    , SqlHelper.SqlParameter("LpcID", obj.LpcID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdate)
                );


            return 0;
        }

        public List<FrzCtnSendKgLinesProcessCE> FrzCtnSendKgLinesProcess_List(FrzCtnSendKgLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "FrzCtnSendKgLinesProcess_L"
                , SqlHelper.SqlParameter("ClpID", obj.ClpID));

            return ObjContext.Translate<FrzCtnSendKgLinesProcessCE>(reader).ToList();
        }

        public List<FrzCtnLinesProcessConfigHourCondRoleCE> FrzCtnLinesProcessConfigHourCondRole_List(FrzCtnLinesProcessConfigHourCondRoleCE obj)
        {
                var reader = SqlHelper.ExecuteDataReader(this, "FrzCtnLinesProcessConfigHourCondRole_L"
                , SqlHelper.SqlParameter("CecID", obj.CecID)
                , SqlHelper.SqlParameter("PchID", obj.PchID)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("TrnID", obj.TrnID)
                );

            return ObjContext.Translate<FrzCtnLinesProcessConfigHourCondRoleCE>(reader).ToList();
        }
    }
}
