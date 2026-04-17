using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {

        public DataTableAdapter SecApprovalCircuitByPagination(DataTableRequest dt)
        {
            SecApprovalCircuit acc = dt.GetFilter<SecApprovalCircuit>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApprovalCircuitCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("SecStatus", acc.SecStatus)
                , SqlHelper.SqlParameter("TypeCircuit", acc.TypeCircuit)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<SecApprovalCircuitCE> list = ObjContext.Translate<SecApprovalCircuitCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public DataTableAdapter SecApprovalCircuitByPosition_P(DataTableRequest dt)
        {
            SecApprovalCircuitCE acc = dt.GetFilter<SecApprovalCircuitCE>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApprovalCircuitByPosition_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("@PstID", acc.PstID)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<SecApprovalCircuitCE> list = ObjContext.Translate<SecApprovalCircuitCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
