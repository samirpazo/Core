using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {
        #region Paginacion
        public DataTableAdapter TaskProyectTarget_P(DataTableRequest obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TaskProyectTarget_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion
        #region Guardar
        public TictaskProyectTarget TaskProyectTarget_Save(TictaskProyectTarget obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TpoID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TictaskProyectTarget>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TictaskProyectTarget>(obj);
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
