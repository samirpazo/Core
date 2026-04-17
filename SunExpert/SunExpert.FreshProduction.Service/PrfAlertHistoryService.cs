using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain.Customize;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public PrfAlertHistory PrfAlertHistory_S(PrfAlertHistory obj)
        {
            PrfAlertHistory alh = new PrfAlertHistory();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.AlhID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfAlertHistory>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfAlertHistory>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return alh;
            }
        }

        public List<TasListSuppliesCE> TasAlertHistory_SuppliesNotRecommended(int FltID, DateTime date)
        {

            List<TasListSuppliesCE> dta = new List<TasListSuppliesCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.FreshProductionRepository.TasAlertHistory_SuppliesNotRecommended(FltID, date);
                    return dta;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

    }
}
