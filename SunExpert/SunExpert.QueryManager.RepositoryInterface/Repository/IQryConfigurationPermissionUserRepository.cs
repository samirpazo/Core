using System.Collections.Generic;
using SunExpert.QueryManager.Domain.Customize;

namespace SunExpert.QueryManager.RepositoryInterface.Repository
{
    public partial interface IQueryManagerRepository
    {
        #region Listar permisos por usuario
        List<QryConfigurationPermissionUserCE> QryConfigurationPermissionUser_List(QryConfigurationPermissionUserCE obj);
        #endregion
    }
}
