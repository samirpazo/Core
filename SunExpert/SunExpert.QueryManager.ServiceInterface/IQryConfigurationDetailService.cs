using System.Collections.Generic;
using SunExpert.QueryManager.Domain.Customize;
using SunExpert.QueryManager.Domain.Entity;

namespace SunExpert.QueryManager.ServiceInterface
{
    public partial interface IQueryManagerService
    {

        #region Listar por modulo
        List<QryConfigurationDetailCE> QryConfigurationDetail_L(QryConfigurationDetailCE obj);
        #endregion

        QryConfigurationDetail QryConfigurationDetail_Save(QryConfigurationDetail obj);

    }
}
