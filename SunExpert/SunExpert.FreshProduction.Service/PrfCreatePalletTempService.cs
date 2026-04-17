using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    //class PrfCreatePalletTemp Service
    public partial class FreshProductionService
    {
        public List<PrfCreatePalletTempCE> PrfCreatePalletTemp_L(PrfCreatePalletTempFilter obj)
        {
            List<PrfCreatePalletTempCE> list = new List<PrfCreatePalletTempCE>();
            try
            {
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    list = uow.FreshProductionRepository.PrfCreatePalletTemp_L(obj);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                //throw ex;
            }
            return list;
        }

        public PrfCreatePalletTemp PrfCreatePalletTemp_S(PrfCreatePalletTemp obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CptID != 0)
                    {
                        uow.FreshProductionRepository.Attach(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add(obj);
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
