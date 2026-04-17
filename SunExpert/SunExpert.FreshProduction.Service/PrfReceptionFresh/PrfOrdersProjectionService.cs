using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfOrdersProjection_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfOrdersProjection_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public PrfReceptionFreshGetCertificateCE PrfOrdersProjection_getCertificate(PrfGetCertificateFilter dr)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfOrdersProjection_getCertificate(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public PrfOrdersProjection PrfOrdersProjection_I(PrfOrdersProjection obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.OrpID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfOrdersProjection>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfOrdersProjection>(obj);
                    }

                    uow.SaveChangesTransaction();
                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
