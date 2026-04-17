using System.Collections.Generic;
using SunExpert.QueryManager.Domain.Customize;

namespace SunExpert.QueryManager.RepositoryInterface.Repository
{
    public partial interface IQueryManagerRepository
    {

        #region Listar por cabecera
        List<QryConfigurationDetailCE> QryConfigurationDetail_L(QryConfigurationDetailCE obj);
        #endregion

    }
}
