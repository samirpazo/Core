using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain.Customize;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {
        #region SecAlert
        public SecTransactionCE SecTransaction_ByAlert(SecAlertCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecTransaction_ByAlert"
                , SqlHelper.SqlParameter("AleID", obj.AleID)
                , SqlHelper.SqlParameter("TypeObject", obj.TypeObject));

            return ObjContext.Translate<SecTransactionCE>(reader).FirstOrDefault();

        }
        public void SecAlert_Check()
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecAlert_Check");


        }
        public DataTableAdapter SecAlert_P(DataTableRequest dt)
        {
            SecAlertCE ats = dt.GetFilter<SecAlertCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecAlert_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("UsrID", ats.UsrID)
                 , SqlHelper.SqlParameter("AleStatus", ats.AleStatus)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SecAlertCE> list = ObjContext.Translate<SecAlertCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion
    }
}
