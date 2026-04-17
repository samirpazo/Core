using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Security.Domain;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.Utility.Service
{
    public partial class UtilityService
    {
        #region Paginacion
        public DataTableAdapter TltTaskProyectPermit_P(DataTableRequest obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTaskProyectPermit_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion

        #region Guardar
        public TltTaskProyectPermit TltTaskProyectPermit_Save(TltTaskProyectPermit obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TppID != 0)
                    {
                        uow.UtilityRepository.Attach<TltTaskProyectPermit>(obj);
                    }
                    else
                    {
                        uow.UtilityRepository.Add<TltTaskProyectPermit>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return obj;
            }
        }
        #endregion
        public void SaveAllPermit(int TkpID, byte TypeNivelUsr, List<SecUserCE> usrs, int usrUpdate)
        {
            string users = "";

            usrs.All(x =>
            {
                users += x.UsrID + ",";
                return true;
            });

            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.UtilityRepository.SaveAllPermit(TkpID, TypeNivelUsr, users, usrUpdate);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        }
    }
}
