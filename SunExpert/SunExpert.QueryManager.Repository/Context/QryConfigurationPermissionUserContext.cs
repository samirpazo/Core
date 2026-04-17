using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.QueryManager.Domain.Customize;

namespace SunExpert.QueryManager.Repository
{
    public partial class QueryManagerContext
    {
        #region Listar permisos por usuario
        public List<QryConfigurationPermissionUserCE> QryConfigurationPermissionUser_List(QryConfigurationPermissionUserCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "QryConfigurationPermissionUser_List"
                    , SqlHelper.SqlParameter("UsrID", obj.UsrID)
                );

            return ObjContext.Translate<QryConfigurationPermissionUserCE>(reader).ToList();
        }
        #endregion
    }
}
