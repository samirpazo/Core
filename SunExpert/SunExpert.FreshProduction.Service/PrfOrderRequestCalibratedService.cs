using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfOrderRequestCalibrated_P(DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter da = new DataTableAdapter();
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    da = uow.FreshProductionRepository.PrfOrderRequestCalibrated_P(dtr);
                }
                return da;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }

        public PrfOrderRequestCalibrated PrfOrderRequestCalibrated_Save(PrfOrderRequestCalibrated obj)
        {
            try
            {

                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    if (obj.OrcID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfOrderRequestCalibrated>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfOrderRequestCalibrated>(obj);
                    }

                    uow.SaveChangesTransaction();
                    return obj;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(Logger.LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }


        #region Order detail
        public List<PrfOrderRequestCalibratedDetailCE> PrfOrderRequestCalibratedDetail_S(PrfOrderRequestCalibratedDetailCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfOrderRequestCalibratedDetail_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion



        #region Obtener las ordenes activas
        public List<PrfOrderRequestCalibratedCE> PrfOrderRequestCalibrated_InProcess()
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfOrderRequestCalibrated_InProcess();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion


    }
}
