using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {


        public List<PrfWeighedByBatchCE> PrfWeighedByBatch_S(string HvsID)
        {
            List<PrfWeighedByBatchCE> list = new List<PrfWeighedByBatchCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfWeighedByBatch_S(HvsID);
                    return list;
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
            }
        }


        #region Weighed By Batch - Cargar Puertas All
        public List<PrfWeighedByBatchDoorCE> PrWeighedByBatchDoorAll_L(PrfWeighedByBatchFilter obj)
        {
            List<PrfWeighedByBatchDoorCE> list = new List<PrfWeighedByBatchDoorCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrWeighedByBatchDoorAll_L(obj);
                    return list;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Weighed By Batch - Cargar Guia de Cosecha
        public List<PrfWeighedByBatchGuideCE> PrWeighedByBatchGuide_L(PrfWeighedByBatchFilter obj)
        {
            List<PrfWeighedByBatchGuideCE> list = new List<PrfWeighedByBatchGuideCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrWeighedByBatchGuide_L(obj);
                    return list;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Weighed By Batch - Cargar Puerta
        public List<PrfWeighedByBatchDoorCE> PrWeighedByBatchDoor_L(PrfWeighedByBatchFilter obj)
        {
            List<PrfWeighedByBatchDoorCE> list = new List<PrfWeighedByBatchDoorCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrWeighedByBatchDoor_L(obj);
                    return list;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Weighed By Batch - Cargar Pesados
        public List<PrfWeighedByBatchCE> PrWeighedByBatch_L(PrfWeighedByBatchFilter obj)
        {
            List<PrfWeighedByBatchCE> list = new List<PrfWeighedByBatchCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrWeighedByBatch_L(obj);
                    return list;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Weighed By Batch - Grabar Pesado
        public PrfWeighedByBatch PrfWeighedByBatch_Save(PrfWeighedByBatch obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.WpbID != 0)
                    {

                        //List<PrfDetailWeighedByBatch> detail = obj.DataDetailWeighedByBatch;
                        //obj.DataDetailWeighedByBatch = null;

                        ////uow.FreshProductionRepository.Attach<PrfWeighedByBatch>(obj);
                        //foreach (var i in detail)
                        //{

                        //}   

                        uow.FreshProductionRepository.Attach<PrfWeighedByBatch>(obj);

                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfWeighedByBatch>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }
        #endregion
    }
}
