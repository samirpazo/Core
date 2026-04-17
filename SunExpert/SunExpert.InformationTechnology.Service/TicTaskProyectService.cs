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
        public DataTableAdapter TicTaskProyect_P(DataTableRequest obj, int requestID)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicTaskProyect_P(obj, requestID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
        #region Guardar
        public TicTaskProyect TicTaskProyect_Save(TicTaskProyect obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TkpID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicTaskProyect>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicTaskProyect>(obj);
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