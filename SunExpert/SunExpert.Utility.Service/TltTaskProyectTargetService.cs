using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.RepositoryInterface.UoW;
using System;

namespace SunExpert.Utility.Service
{
    public partial class UtilityService
    {
        #region Paginacion
        public DataTableAdapter TltTaskProyectTarget_P(DataTableRequest obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTaskProyectTarget_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion
        #region Guardar
        public TltTaskProyectTarget TltTaskProyectTarget_Save(TltTaskProyectTarget obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TpoID != 0)
                    {
                        uow.UtilityRepository.Attach<TltTaskProyectTarget>(obj);
                    }
                    else
                    {
                        uow.UtilityRepository.Add<TltTaskProyectTarget>(obj);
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
    }
}
