using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.Security.Domain;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnWorkerAllowanceByPagination(DataTableRequest dt)
        {
            HmnWorkerAllowanceCE obj = dt.GetFilter<HmnWorkerAllowanceCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnWorkerAllowanceCE_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("TypePayroll", obj.TypePayroll)
               , SqlHelper.SqlParameter("TypeGroup", obj.TypeGroup)
               , SqlHelper.SqlParameter("TypeIncident", obj.TypeIncident)
                , SqlHelper.SqlParameter("WacBeginDate", obj.WacBeginDate)
               , SqlHelper.SqlParameter("WacEndDate", obj.WacEndDate)
                , SqlHelper.SqlParameter("Everybody", obj.Everybody)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnWorkerAllowanceCE> list = ObjContext.Translate<HmnWorkerAllowanceCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public HmnWorkerAllowanceCE HmnWorkerAllowanceCERecord(HmnWorkerAllowanceCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnWorkerAllowanceCE_S"
                , SqlHelper.SqlParameter("WacID", obj.WacID)
            );


            return ObjContext.Translate<HmnWorkerAllowanceCE>(reader).FirstOrDefault();
        }
        public DataTable HmnWorkerAllowanceReportReceive(HmnWorkerAllowanceCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnWorkerAllowanceCEReport_Receive"
               , SqlHelper.SqlParameter("TypePayroll", obj.TypePayroll)
                , SqlHelper.SqlParameter("TypeGroup", obj.TypeGroup)
                 , SqlHelper.SqlParameter("TypeIncident", obj.TypeIncident)
               , SqlHelper.SqlParameter("WacBeginDate", obj.WacBeginDate)
               , SqlHelper.SqlParameter("WacEndDate", obj.WacEndDate)
                , SqlHelper.SqlParameter("Everybody", obj.Everybody)

           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public HmnWorkerAllowanceCE HmnWorkerAllowanceCE_Document(string PrsDocumentNumber, int UsrID, string WacBeginDate, byte TypeIncident)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPersonCEDocument_Allowance"
                , SqlHelper.SqlParameter("PrsDocumentNumber", PrsDocumentNumber)
                , SqlHelper.SqlParameter("UsrID", UsrID)
                , SqlHelper.SqlParameter("WacBeginDate", WacBeginDate)
                , SqlHelper.SqlParameter("TypeIncident", TypeIncident)
            );
            return ObjContext.Translate<HmnWorkerAllowanceCE>(reader).FirstOrDefault();


        }
        public SecOption HmnWorkerAllowanceCE_VerificationOption(SecOption obj, int requestID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnWorkerAllowanceCE_VerificationOption"
                , SqlHelper.SqlParameter("UsrID", requestID)
                , SqlHelper.SqlParameter("OptCode", obj.OptCode)
            );
            return ObjContext.Translate<SecOption>(reader).FirstOrDefault();
        }
    }
}
