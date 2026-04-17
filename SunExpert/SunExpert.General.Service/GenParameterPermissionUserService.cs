using SunExpert.General.Domain.Entity;
using SunExpert.General.RepositoryInterface;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        public GenParameterPermissionUser ParameterPermissionUser_Save(GenParameterPermissionUser obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PpsID != 0)
                    {
                        uow.GeneralRepository.Attach<GenParameterPermissionUser>(obj);
                    }
                    else
                    {
                        uow.GeneralRepository.Add<GenParameterPermissionUser>(obj);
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

        public List<GenParameterPermissionUser> ParameterPermissionUser_L(GenParameterPermissionUser obj)
        {
            List<GenParameterPermissionUser> list = new List<GenParameterPermissionUser>();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.ParameterPermissionUser_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
    }
}
