using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public List<PrfSupplyingCE> PrfSupplying_L()
        {

            List<PrfSupplyingCE> list = new List<PrfSupplyingCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfSupplying_L();
                    return list;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        #region Supplying - Listar Parihuelas pendientes por abastecer
        public List<PrfSupplyingEarringCE> PrfSupplyingEarring_L(PrfSupplyingFilter obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfSupplyingEarring_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Supplying Detail - Save
        public PrfSupplyingDetail PrfSupplying_Save(PrfSupplyingDetail obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SpdID != 0)
                        uow.FreshProductionRepository.Attach<PrfSupplyingDetail>(obj);
                    else
                        uow.FreshProductionRepository.Add<PrfSupplyingDetail>(obj);

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                return obj;
            }
        }
        #endregion


        public List<PrfSupplyingEarringCE> PrfSupplyingEarringDetail_L(PrfSupplyingFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfSupplyingEarringDetail_L(obj);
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
