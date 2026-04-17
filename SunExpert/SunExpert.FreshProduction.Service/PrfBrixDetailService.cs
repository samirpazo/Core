using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using System;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public PrfBrixDetail PrfBrixDetail_save(PrfBrixDetail obj)
        {
            PrfBrixDetail mrs = new PrfBrixDetail();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.BrdID != 0)

                        uow.FreshProductionRepository.Attach<PrfBrixDetail>(obj);

                    else uow.FreshProductionRepository.Add<PrfBrixDetail>(obj);

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return mrs;
            }
        }

        public PrfBrixDetail PrfBrixDetail_S(PrfBrixDetail brixDetail)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (brixDetail.BrdID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfBrixDetail>(brixDetail);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfBrixDetail>(brixDetail);
                    }

                    uow.SaveChangesTransaction();
                    //uow.FreshProductionRepository.prfbrix
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return brixDetail;
            }
        }

        public PrfBrix PrfBrix_S(PrfBrix brix)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (brix.BrxID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfBrix>(brix);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfBrix>(brix);
                    }

                    uow.SaveChangesTransaction();

                    var brixdb = uow.FreshProductionRepository.PrfBrixGetByForeman_L(brix.RcfID.Value, brix.NtpIDForeman);

                    return brixdb;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
