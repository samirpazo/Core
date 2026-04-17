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
        #region Save
        public QryConfigurationPermissionUser QryConfigurationPermissionUser_Save(QryConfigurationPermissionUser obj)
        {
            using (IQueryManagerUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.QryID != 0)
                    {
                        uow.QueryManagerRepository.Attach<QryConfigurationPermissionUser>(obj);
                    }
                    else
                    {
                        uow.QueryManagerRepository.Add<QryConfigurationPermissionUser>(obj);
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
        #endregion

        #region Listar permisos por usuario
        public List<QryConfigurationPermissionUserCE> QryConfigurationPermissionUser_List(QryConfigurationPermissionUserCE obj)
        {
            List<QryConfigurationPermissionUserCE> list = new List<QryConfigurationPermissionUserCE>();
            using (IQueryManagerUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.QueryManagerRepository.QryConfigurationPermissionUser_List(obj);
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
        #endregion
    }
}
