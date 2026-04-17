using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public PrfSampleQualityDamageDetail PrfSampleQualityDamageDetail_Save(PrfSampleQualityDamageDetail obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SqdID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfSampleQualityDamageDetail>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfSampleQualityDamageDetail>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }


        public List<PrfSampleQualityDamageCE> PrfSampleQualityDamageDetail_SumGroup(int RcfID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfSampleQualityDamageDetail_SumGroup(RcfID);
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
