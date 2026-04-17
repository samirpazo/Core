using System.Collections.Generic;
using SunExpert.QueryManager.Domain.Customize;
using SunExpert.QueryManager.Domain.Entity;

namespace SunExpert.QueryManager.ServiceInterface
{
    public partial interface IQueryManagerService
    {
        #region Save
        QryConfigurationPermissionUser QryConfigurationPermissionUser_Save(QryConfigurationPermissionUser obj);
        #endregion

        #region Listar permisos por usuario
        List<QryConfigurationPermissionUserCE> QryConfigurationPermissionUser_List(QryConfigurationPermissionUserCE obj);
        #endregion
    }
}
