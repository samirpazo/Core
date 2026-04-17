using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public HmnHouseHoldAllowanceCE HmnHouseHoldAllowanceCERecord(HmnHouseHoldAllowanceCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnHouseHoldAllowanceCE_S"
                , SqlHelper.SqlParameter("WkrID", obj.WkrID)
            );


            return ObjContext.Translate<HmnHouseHoldAllowanceCE>(reader).FirstOrDefault();
        }
        public DataTableAdapter HmnHouseholdAllowanceByPagination(DataTableRequest dt, int parameter)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnHouseholdAllowanceCE_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("Parameter", parameter)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnHouseHoldAllowanceCE> list = ObjContext.Translate<HmnHouseHoldAllowanceCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public DataTable HmnHouseholdAllowanceReportReceive(HmnHouseholdAllowance obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnHouseholdAllowanceReport_Receive"
               , SqlHelper.SqlParameter("HacPayDateInit", obj.HacPayDate)
               , SqlHelper.SqlParameter("HacPayDateEnd", obj.HacRegisterDate)
               , SqlHelper.SqlParameter("TypePayrollGroup", obj.HacID)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTable HmnHouseholdAllowanceReport18Years(HmnHouseholdAllowance obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnHouseholdAllowanceReport_18Years"
               , SqlHelper.SqlParameter("EndDate", obj.HacRegisterDate)
           );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTable HmnHouseHoldAllowanceReport_Only18Years()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnHouseHoldAllowanceReport_Only18Years"
           );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTable HmnHouseholdAllowanceReportChild(HmnHouseholdAllowance obj)
        {
            var reader = SqlHelper.ExecuteToDateTable(this
               , "HmnHouseholdAllowanceReport_Child"
           );


            return reader;
        }

        #region HmnHouseHoldAllowanceDetail
        public DataTableAdapter HmnHouseHoldAllowanceDetailByPagination(DataTableRequest dt, HmnHouseHoldAllowanceDetailCE had)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnHouseHoldAllowanceDetailCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("HacID", had.HacID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnHouseHoldAllowanceDetailCE> list = ObjContext.Translate<HmnHouseHoldAllowanceDetailCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region HmnHouseHoldAllowanceDocument
        public DataTableAdapter HmnHouseholdAllowanceDocumentByPagination(DataTableRequest dt)
        {
            HmnHouseholdAllowanceDocument obj = dt.GetFilter<HmnHouseholdAllowanceDocument>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnHouseHoldAllowanceDocumentetailCE_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("HadID", obj.HadID)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnHouseHoldAllowanceDocumentCE> list = ObjContext.Translate<HmnHouseHoldAllowanceDocumentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion
    }
}
