using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.QueryManager.Domain.Customize;

namespace SunExpert.QueryManager.Repository
{
    public partial class QueryManagerContext
    {

        #region Listar por cabecera
        public List<QryConfigurationDetailCE> QryConfigurationDetail_L(QryConfigurationDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "QryConfigurationDetail_L",
                    SqlHelper.SqlParameter("QryID", obj.QryID)
                );

            return ObjContext.Translate<QryConfigurationDetailCE>(reader).ToList();
        }
        #endregion

    }
}
