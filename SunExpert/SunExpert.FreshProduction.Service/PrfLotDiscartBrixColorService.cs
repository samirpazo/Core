using System;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public PrfLotDiscartBrixColor PrfLotDiscartBrixColor_S(PrfLotDiscartBrixColor obj)
        {
            PrfLotDiscartBrixColor ldb = new PrfLotDiscartBrixColor();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.LbcID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfLotDiscartBrixColor>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfLotDiscartBrixColor>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return ldb;

        }

    }
}
