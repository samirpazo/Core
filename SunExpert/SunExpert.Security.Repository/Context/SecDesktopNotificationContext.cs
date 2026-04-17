using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain.Customize;

namespace SunExpert.Security.Repository
{
    //internal class SecDesktopNotificationContext
    public partial class SecurityContext
    {
        public DataTableAdapter SecDesktopNotificationByPagination(DataTableRequest dt)
        {
            var ats = dt.GetFilter<SecDesktopNotificationCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecDesktopNotificationCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("UsrID", ats.UsrID)

            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SecDesktopNotificationCE> list = ObjContext.Translate<SecDesktopNotificationCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<SecDesktopNotificationCE> SecDesktopNotificationCE_L(SecDesktopNotificationCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "SecDesktopNotificationCE_L"

            );

            List<SecDesktopNotificationCE> list = ObjContext.Translate<SecDesktopNotificationCE>(reader).ToList();


            return list;
        }
    }
}
