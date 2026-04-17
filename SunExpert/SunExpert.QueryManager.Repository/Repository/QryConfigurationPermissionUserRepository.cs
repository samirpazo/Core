using System.Collections.Generic;
using SunExpert.QueryManager.Domain.Customize;

namespace SunExpert.QueryManager.Repository
{
    public partial class QueryManagerRepository
    {
        #region Listar permisos por usuario
        public List<QryConfigurationPermissionUserCE> QryConfigurationPermissionUser_List(QryConfigurationPermissionUserCE obj)
        {
            return _DbContext.QryConfigurationPermissionUser_List(obj);
        }
        #endregion
    }
}
