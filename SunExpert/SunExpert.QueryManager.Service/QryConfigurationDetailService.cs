using SunExpert.Logger;
using SunExpert.QueryManager.Domain.Customize;
using SunExpert.QueryManager.Domain.Entity;
using SunExpert.QueryManager.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.QueryManager.Service
{
    public partial class QueryManagerService
    {

        #region Listar por cabecera
        public List<QryConfigurationDetailCE> QryConfigurationDetail_L(QryConfigurationDetailCE obj)
        {
            using (IQueryManagerUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.QueryManagerRepository.QryConfigurationDetail_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        public QryConfigurationDetail QryConfigurationDetail_Save(QryConfigurationDetail obj)
        {

            using (IQueryManagerUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.QryID != 0)
                    {
                        uow.QueryManagerRepository.Attach<QryConfigurationDetail>(obj);
                    }
                    else
                    {
                        uow.QueryManagerRepository.Add<QryConfigurationDetail>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }

        }

    }
}
