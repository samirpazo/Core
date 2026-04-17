
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Linq;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {
        #region User
        public SecUser SecUser(int usrID)
        {
            var obj = SqlHelper.ExecuteFunction<SecUser>(this
               , "SecUser_S"
               , SqlHelper.ObjectParameter("UsrID", usrID)

           );
            SecUser usr = obj.FirstOrDefault();

            return usr;
        }

        public DataTableAdapter SecUsersByPagination(DataTableRequest dt)
        {
            SecUser usr = dt.GetFilter<SecUser>();
    
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecUserCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("SecStatus", usr.SecStatus)
                , SqlHelper.SqlParameter("UsrStatus", usr.UsrStatus)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SecUserCE> list = ObjContext.Translate<SecUserCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion
    }
}
