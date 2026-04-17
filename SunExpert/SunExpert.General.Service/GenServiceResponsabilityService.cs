using System;
using System.Collections.Generic;
using SunExpert.General.Domain.Entity;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        public DataTableAdapter GenServiceResponsability_P(DataTableRequest dtr)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenServiceResponsability_P(dtr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }

        public GenServiceResponsability GenServiceResponsability_S(GenServiceResponsability obj)
        {

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RpdID != 0)
                    {
                        uow.GeneralRepository.Attach<GenServiceResponsability>(obj);
                    }
                    else
                    {
                        uow.GeneralRepository.Add<GenServiceResponsability>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }

        public List<GenServiceResponsability> GenServiceResponsability_L()
        {
            try
            {
                List<GenServiceResponsability> list = new List<GenServiceResponsability>();
                using (IGeneralUoW uow = GetUoWInstance())
                {
                    list = uow.GeneralRepository.GenServiceResponsability_L();
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
    }
}
