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
        public DataTableAdapter HmnAdmonitionByPagination(DataTableRequest dt, HmnAdmonitionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnAdmonitionCE_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("TypePayroll", obj.TypePayroll)
               , SqlHelper.SqlParameter("TypeAdmonition", obj.TypeAdmonition)

           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnAdmonitionCE> list = ObjContext.Translate<HmnAdmonitionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public HmnAdmonitionCE HmnAdminitionByNtpID(int NtpID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnAdmonitionByNtpID"
                , SqlHelper.SqlParameter("NtpID", NtpID)
            );

            HmnAdmonitionCE r = ObjContext.Translate<HmnAdmonitionCE>(reader).FirstOrDefault();

            return r;
        }
        public HmnAdmonitionCE HmnAdmonitionCERecord(HmnAdmonitionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnAdmonitionCE_S"
                , SqlHelper.SqlParameter("AdmID", obj.AdmID)
            );


            return ObjContext.Translate<HmnAdmonitionCE>(reader).FirstOrDefault();
        }
        public HmnAdmonitionCE HmnAdmonitionCE_Admonition(HmnAdmonitionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnAdmonitionCE_Admonition"
                , SqlHelper.SqlParameter("AdmID", obj.AdmID)
            );
            return ObjContext.Translate<HmnAdmonitionCE>(reader).FirstOrDefault();
        }
        public DataTable HmnAdmonitionReportReceive(HmnAdmonitionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnAdmonitionCE_Report"
               , SqlHelper.SqlParameter("TypePayroll", obj.TypePayroll)
               , SqlHelper.SqlParameter("TypeAdmonition", obj.TypeAdmonition)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        #region HmnAdmonitionDocument
        public DataTableAdapter HmnAdmonitionDocumentCEByAdmonitionPagination(DataTableRequest dt)
        {
            HmnAdmonitionCE obj = dt.GetFilter<HmnAdmonitionCE>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnAdmonitionDocumentCE_AdmonitionP"
                , SqlHelper.SqlParameter("AdmID", obj.AdmID)
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnAdmonitionDocumentCE> list = ObjContext.Translate<HmnAdmonitionDocumentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }
        #endregion
        public HmnAdmonitionCE HmnAdmonition_changeStatus(HmnAdmonitionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnAdmonition_changeStatus"
                , SqlHelper.SqlParameter("AdmID", obj.AdmID)
                , SqlHelper.SqlParameter("AdmStatus", obj.AdmStatus)
            );
            return ObjContext.Translate<HmnAdmonitionCE>(reader).FirstOrDefault();
        }
    }
}
