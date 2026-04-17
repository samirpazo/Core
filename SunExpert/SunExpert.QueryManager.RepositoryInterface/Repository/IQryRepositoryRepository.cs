using SunExpert.Helper.Plugin;
using SunExpert.QueryManager.Domain.Customize;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.QueryManager.RepositoryInterface.Repository
{
    public partial interface IQueryManagerRepository
    {

        DataTableAdapter QryConfiguration_P(DataTableRequest dt);


        #region Listar por modulo
        List<QryConfigurationCE> QryConfiguration_L(QryConfigurationCE obj);
        #endregion


        #region Metodo General
        DataTable QryGeneral(QryConfigurationCE obj);
        #endregion

        #region Execuet SQL
        DataTable QryExecuteSQL(QryTransactSQL obj);
        DataTable ExecuteStoredProcedureSafely(QryTransactSQL obj);
        QryTokenCE QryPaginationToken_L(int requestID);
        QryTokenCE QryPaginationToken_V(Guid? Token);
        QryTokenCE QryCreatedToken_I(int requestID);
        #endregion

    }
}
