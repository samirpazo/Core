using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public PrfTagPresentationSupervisor PrfTagPresentationSupervisor_S(PrfTagPresentationSupervisor obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TpsID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfTagPresentationSupervisor>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfTagPresentationSupervisor>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

            return obj;
        }

        public List<PrfTagPresentationSupervisorCE> PrfTagPresentationSupervisor_Print(byte TypeArea)
        {
            List<PrfTagPresentationSupervisorCE> tps = new List<PrfTagPresentationSupervisorCE>();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    tps = uow.FreshProductionRepository.PrfTagPresentationSupervisor_Print(TypeArea);
                }
                catch (Exception ex)
                {

                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

            return tps;
        }

        public List<PrfTagLotproductionCE> PrfTagLotproduction_List(PrfTagLotproductionCE obj)
        {
            List<PrfTagLotproductionCE> list = new List<PrfTagLotproductionCE>();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfTagLotproduction_List(obj);
                }
                catch (Exception ex)
                {

                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

            return list;
        }

    }
}
