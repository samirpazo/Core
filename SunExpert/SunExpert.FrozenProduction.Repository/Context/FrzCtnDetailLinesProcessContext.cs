using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public FrzCtnDetailLinesProcessCE FrzCtnTablesByGroup(FrzCtnDetailLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnTablesByGroup"
               , SqlHelper.SqlParameter("CttID", obj.CttID)
               , SqlHelper.SqlParameter("ClpID", obj.ClpID)
               );

            return ObjContext.Translate<FrzCtnDetailLinesProcessCE>(reader).FirstOrDefault();
        }



        //public int FrzCtnTransferGroup_Upd(int PgdID, int PdgID, int UsrCreateID, int UsrUpdateID)
        public int FrzCtnTransferGroup_Upd(FrzCtnDetailLinesProcessCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnTransferGroup_Upd"
                    //, SqlHelper.SqlParameter("PgdID", obj. PgdID)
                    , SqlHelper.SqlParameter("DlpID", obj.DlpID)
                    , SqlHelper.SqlParameter("PdgID", obj.PdgID)
                    , SqlHelper.SqlParameter("ClpID", obj.ClpID)
                    , SqlHelper.SqlParameter("CttID", obj.CttID)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                    , SqlHelper.SqlParameter("DlpHourEndEstation", obj.DlpHourEndEstation)
                    , SqlHelper.SqlParameter("TrnID", obj.TrnID)
                );


            return 0;
        }
    }
}
