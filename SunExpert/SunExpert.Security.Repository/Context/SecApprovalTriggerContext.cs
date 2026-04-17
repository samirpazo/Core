using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {
        public DataTableAdapter SecApprovalTriggerByPagination(DataTableRequest dt)
        {
            SecApprovalTrigger atg = dt.GetFilter<SecApprovalTrigger>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApprovalTriggerCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("AccID", atg.AccID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SecApprovalTriggerCE> list = ObjContext.Translate<SecApprovalTriggerCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
