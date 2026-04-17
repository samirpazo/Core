using System;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        #region Guardar
        public void GenCompany_Save(GenCompany obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CpyID == 0)
                    {
                        uow.GeneralRepository.Add<GenCompany>(obj);
                    }
                    else
                    {
                        uow.GeneralRepository.Attach<GenCompany>(obj);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Paginación
        public DataTableAdapter GenCompany_P(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenCompany_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
        #endregion

        #region Buscar compañia por Ruc
        public GenCompanyCE GenCompany_SearchByRuc(GenCompanyCE filter)
        {
            GenCompanyCE dta;
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenCompany_SearchByRuc(filter);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
        #endregion
    }
}
