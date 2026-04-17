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
        public DataTableAdapter GenPositionTrainings_P(DataTableRequest dtr)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPositionTrainings_P(dtr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }

        public GenPositionTrainings GenPositionTrainings_S(GenPositionTrainings obj)
        {

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TnsID != 0)
                    {
                        uow.GeneralRepository.Attach<GenPositionTrainings>(obj);
                    }
                    else
                    {
                        uow.GeneralRepository.Add<GenPositionTrainings>(obj);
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
    }
}
