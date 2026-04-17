using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {
        #region Paginacion
        public DataTableAdapter TicTaskProyectPermit_P(DataTableRequest obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTaskProyectPermit_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion

        #region Guardar
        public TicTaskProyectPermit TicTaskProyectPermit_Save(TicTaskProyectPermit obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TppID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicTaskProyectPermit>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicTaskProyectPermit>(obj);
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

            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.InformationTechnologyRepository.SaveAllPermit(TkpID, TypeNivelUsr, users, usrUpdate);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        }
    }
}
