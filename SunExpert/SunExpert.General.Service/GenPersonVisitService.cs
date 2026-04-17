using System;
using System.Collections.Generic;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Filter;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        #region Paginacion
        public DataTableAdapter GenPersonVisit_P(DataTableRequest obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenPersonVisit_P(obj);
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
        public GenPersonVisit GenPersonVisit_Save(GenPersonVisit obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PrvID != 0)
                    {
                        uow.GeneralRepository.Attach<GenPersonVisit>(obj);
                    }
                    else
                    {
                        uow.GeneralRepository.Add<GenPersonVisit>(obj);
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

        #region Guardardo Masivo
        public void GenPersonVisit_SaveMassive(List<GenPersonVisit> list)
        {


            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {

                    uow.Add<GenPersonVisit>(list);
                    uow.SaveChangesTransaction();

                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region GenPersonVisit Por Doc y Fecha
        public List<GenPersonVisitCE> GenPersonVisit_ByDocAndDate(GenPersonVisitFilter obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenPersonVisit_ByDocAndDate(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
    }
}
