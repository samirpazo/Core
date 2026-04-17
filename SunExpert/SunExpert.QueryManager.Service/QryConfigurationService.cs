using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.QueryManager.Domain.Customize;
using SunExpert.QueryManager.Domain.Entity;
using SunExpert.QueryManager.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.QueryManager.Service
{
    public partial class QueryManagerService
    {

        public DataTableAdapter QryConfiguration_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IQueryManagerUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.QueryManagerRepository.QryConfiguration_P(dt);
                    // 
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }


        public QryConfiguration QryConfiguration_Save(QryConfiguration obj)
        {

            using (IQueryManagerUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.QryID != 0)
                    {
                        uow.QueryManagerRepository.Attach<QryConfiguration>(obj);
                    }
                    else
                    {
                        uow.QueryManagerRepository.Add<QryConfiguration>(obj);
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



        #region Listar por modulo
        public List<QryConfigurationCE> QryConfiguration_L(QryConfigurationCE obj)
        {
            using (IQueryManagerUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.QueryManagerRepository.QryConfiguration_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion


        #region Metodo General
        public DataTable QryGeneral(QryConfigurationCE obj)
        {
            using (IQueryManagerUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.QueryManagerRepository.QryGeneral(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Execute SQL
        public DataTable QryExecuteSQL(QryTransactSQL obj)
        {
            using (IQueryManagerUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.QueryManagerRepository.QryExecuteSQL(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public QryTokenCE QryPaginationToken_L(int requestID)
        {
            using (IQueryManagerUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.QueryManagerRepository.QryPaginationToken_L(requestID);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public QryTokenCE QryPaginationToken_V(Guid? Token)
        {
            using (IQueryManagerUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.QueryManagerRepository.QryPaginationToken_V(Token);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public QryTokenCE QryCreatedToken_I(int requestID)
        {
            using (IQueryManagerUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.QueryManagerRepository.QryCreatedToken_I(requestID);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTable ExecuteStoredProcedureSafely(QryTransactSQL obj)
        {
            using (IQueryManagerUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.QueryManagerRepository.ExecuteStoredProcedureSafely(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

    }
}
