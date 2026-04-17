using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {
        public DataTableAdapter SecApprovalTransactionByPagination(DataTableRequest dt)
        {
            SecApprovalTransaction ats = dt.GetFilter<SecApprovalTransaction>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApprovalTransactionCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("SecStatus", ats.SecStatus)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SecApprovalTransactionCE> list = ObjContext.Translate<SecApprovalTransactionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public SecAlertCE SecApprovalTransactionApproved(SecApprovalTransactionCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApprovalCircuit_Trigger"
                , SqlHelper.SqlParameter("TypeCircuit", obj.TypeApproval)
                , SqlHelper.SqlParameter("UsrID", obj.UsrCreateID)
                , SqlHelper.SqlParameter("UsrIDTrigger", obj.UsrIDTrigger)
                   , SqlHelper.SqlParameter("AtsObservation", obj.AtsObservation)
                , SqlHelper.SqlParameter("DocEntry", obj.DocEntry)
                 , SqlHelper.SqlParameter("Approved", (byte)0)
                , SqlHelper.SqlParameter("AtsStatus", obj.AtsStatus)

                , SqlHelper.SqlParameter("DocumentNumber"   , obj.DocumentNumber)
                , SqlHelper.SqlParameter("AccID"            , obj.AccID)
                , SqlHelper.SqlParameter("UsrUpdateID"      , obj.UsrUpdateID)
                , SqlHelper.SqlParameter("AtsIDTrigger"     , obj.AtsID)
                , SqlHelper.SqlParameter("AtsAttach1", obj.AtsAttach1)
            );
            SecAlertCE trs = ObjContext.Translate<SecAlertCE>(reader).FirstOrDefault();

            return trs;
        }

        public List<SecApprovalCircuitCE> SecCircuit_ListByTrigger(SecApprovalTransactionCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecCircuit_ListByTrigger"
                , SqlHelper.SqlParameter("TypeCircuit", dt.TypeApproval)
                , SqlHelper.SqlParameter("UsrIDTrigger", dt.UsrIDTrigger)
                , SqlHelper.SqlParameter("DocEntry", dt.DocEntry)
            );
            List<SecApprovalCircuitCE> list = ObjContext.Translate<SecApprovalCircuitCE>(reader).ToList();

            return list;
        }
        public DataTableAdapter SecApprovalCircuitCE_S(DataTableRequest dr)
        {
            SecUserCE obj = dr.GetFilter<SecUserCE>();
            CtrContractCE ctr = dr.GetFilter<CtrContractCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "SecApprovalCircuitCE_S"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
               , SqlHelper.SqlParameter("UsrID", obj.UsrID)
               , SqlHelper.SqlParameter("PstID", ctr.PstID)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<SecApprovalTransactionCE>(reader).ToList(), rt);
            return da;
        }

    }
}
