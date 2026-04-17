using System;
using System.Data;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzfrozenSampling_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzfrozenSampling_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public FrzfrozenSampling FrzfrozenSampling_Save(FrzfrozenSampling obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    //obj.FfsHour = DateTime.Now;
                    if (obj.FfsID != 0)
                    {

                        uow.FrozenProductionRepository.Attach<FrzBrixFrozen>(obj.DataBrixFrozen);
                        uow.FrozenProductionRepository.Attach<FrzColorFrozen>(obj.DataColorFrozen);
                        uow.FrozenProductionRepository.Attach<FrzDamageFrozen>(obj.DataDamageFrozen);
                        uow.FrozenProductionRepository.Attach<FrzFirmnessFrozen>(obj.DataFirmnessFrozen);
                        uow.FrozenProductionRepository.Attach<FrzTasteFrozen>(obj.DataTasteFrozen);
                        uow.FrozenProductionRepository.Attach<FrzPhFrozen>(obj.DataPhFrozen);
                        uow.FrozenProductionRepository.Attach<FrzMaturityFrozen>(obj.DataMaturityFrozen);
                        uow.FrozenProductionRepository.Attach<FrzSizeFrozen>(obj.DataSizeFrozen);
                        uow.FrozenProductionRepository.Attach<FrzAcidityFrozen>(obj.DataAcidityFrozen);

                        obj.DataBrixFrozen = null;
                        obj.DataColorFrozen = null;
                        obj.DataDamageFrozen = null;
                        obj.DataFirmnessFrozen = null;
                        obj.DataTasteFrozen = null;
                        obj.DataPhFrozen = null;
                        obj.DataMaturityFrozen = null;
                        obj.DataSizeFrozen = null;
                        obj.DataAcidityFrozen = null;

                        uow.FrozenProductionRepository.Attach<FrzfrozenSampling>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzfrozenSampling>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }

        public DataTable PrfReport_sampling_RPdf(FrzfrozenSamplingCE obj)
        {
            try
            {
                using (IFrozenProductionUoW uow = GetUoWInstance())
                {
                    return uow.FrozenProductionRepository.PrfReport_sampling_RPdf(obj);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public FrzfrozenSamplingCE FrzfrozenSampling_S(FrzfrozenSamplingCE obj)
        {
            FrzfrozenSamplingCE list = new FrzfrozenSamplingCE();

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzfrozenSampling_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return list;
        }

        public FrzfrozenSampling FrzfrozenSampling_Delete(FrzfrozenSampling obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FfsID != 0)
                    {

                        uow.FrozenProductionRepository.Attach<FrzfrozenSampling>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzfrozenSampling>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }

        public FrzfrozenSamplingCE samplingSearch_LlpID(FrzfrozenSamplingCE obj)
        {
            FrzfrozenSamplingCE list = new FrzfrozenSamplingCE();

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.samplingSearch_LlpID(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return list;
        }

    }
}
