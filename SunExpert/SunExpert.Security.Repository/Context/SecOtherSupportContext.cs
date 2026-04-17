
using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {
        #region UserOtherApplication  
        public void SecUserCEByOtherApplication(SecUserCE obj)
        {
            SqlHelper.ExecuteSqlCommand(this
                , "SecUserCE_OtherApplication"
                , SqlHelper.SqlParameter("TypeApp", obj.SecStatus)
                , SqlHelper.SqlParameter("UsrName", obj.UsrName)
                , SqlHelper.SqlParameter("UsrPassword", obj.UsrPassword)
                );
        }
        public List<SecUserCE> SecUserCEListByOtherApplication(SecUserCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecUserCE_OtherApplicationList"
                , SqlHelper.SqlParameter("TypeApp", obj.SecStatus)
            );

            List<SecUserCE> list = ObjContext.Translate<SecUserCE>(reader).ToList();

            return list;
        }
        #endregion

    }
}
