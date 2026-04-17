using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {
        public List<SecApprovalLevelsCE> SecApprovalLevelsByDocument(SecApprovalTransactionCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApprovalLevels_ByDocument"
                , SqlHelper.SqlParameter("DocEntry", obj.DocEntry)
                , SqlHelper.SqlParameter("TypeObject", obj.TypeApproval)
            );


            List<SecApprovalLevelsCE> list = ObjContext.Translate<SecApprovalLevelsCE>(reader).ToList();

            return list;
        }
        public DataTableAdapter SecApprovalLevelsByPagination(DataTableRequest dt)
        {
            SecApprovalLevels alv = dt.GetFilter<SecApprovalLevels>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecApprovalLevelsCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("AccID", alv.AccID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SecApprovalLevelsCE> list = ObjContext.Translate<SecApprovalLevelsCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
