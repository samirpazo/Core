using System.Collections.Generic;
using SunExpert.QueryManager.Domain.Customize;

namespace SunExpert.QueryManager.Repository
{
    public partial class QueryManagerRepository
    {

        #region Listar por cabecera
        public List<QryConfigurationDetailCE> QryConfigurationDetail_L(QryConfigurationDetailCE obj)
        {
            return _DbContext.QryConfigurationDetail_L(obj);
        }
        #endregion

    }
}
