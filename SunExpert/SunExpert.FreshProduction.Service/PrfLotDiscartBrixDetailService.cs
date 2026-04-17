using System;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public PrfLotDiscartBrixDetail PrfLotDiscartBrixDetail_S(PrfLotDiscartBrixDetail obj)
        {
            PrfLotDiscartBrixDetail ldb = new PrfLotDiscartBrixDetail();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.LbdID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfLotDiscartBrixDetail>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfLotDiscartBrixDetail>(obj);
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
