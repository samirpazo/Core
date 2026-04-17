using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        public List<FrzCtnLinesProcessCutCE> FrzCtnOutputWeihgtConditioned(FrzCtnLinesProcessCutCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnOutputWeihgtConditioned"
               , SqlHelper.SqlParameter("PklID", obj.PklID)
               );

            return ObjContext.Translate<FrzCtnLinesProcessCutCE>(reader).ToList();

        }


        public int FrzCtnLinesProcessCut_Save(FrzCtnLinesProcessCutCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnLinesProcessCut_I"


                    , SqlHelper.SqlParameter("ClpID", obj.ClpID)
                    , SqlHelper.SqlParameter("CttID", obj.CttID)
                    , SqlHelper.SqlParameter("LpcQuantityJaba", obj.LpcQuantityJaba)
                    , SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                    , SqlHelper.SqlParameter("DtbID", obj.DtbID)
                    , SqlHelper.SqlParameter("PchDateEnd", obj.PchDateEnd)


                );


            return 0;

        }
    }
}
