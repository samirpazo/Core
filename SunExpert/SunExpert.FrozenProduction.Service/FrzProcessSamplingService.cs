using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    //public class FrzProcessSamplingService
    public partial class FrozenProductionService
    {

        public FrzProcessSampling FrzProcessSampling_Save(FrzProcessSampling obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PcsID != 0)
                    {
                        var listDetails = obj.FrzProcessSamplingDetail;

                        obj.FrzProcessSamplingDetail = null;

                        uow.FrozenProductionRepository.Attach(obj);

                        if (listDetails != null)
                        {
                            foreach (var detail in listDetails)
                            {
                                detail.PcsID = obj.PcsID;

                                var defectList = detail.FrzProcessSamplingDefects;

                                detail.FrzProcessSamplingDefects = null;

                                if (detail.PsgID == 0)
                                {
                                    uow.FrozenProductionRepository.Add(detail);
                                }
                                else
                                {
                                    uow.FrozenProductionRepository.Attach(detail);
                                }

                                if (defectList != null)
                                {
                                    foreach (var defect in defectList)
                                    {
                                        defect.PsgID = detail.PsgID;

                                        if (defect.PsdID == 0)
                                        {
                                            uow.FrozenProductionRepository.Add(defect);
                                        }
                                        else
                                        {
                                            uow.FrozenProductionRepository.Attach(defect);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add(obj);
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


        public List<FrzProcessSamplingCE> FrzCtnLinesProcessSampling_L(FrzProcessSamplingCE obj)
        {
            List<FrzProcessSamplingCE> list = new List<FrzProcessSamplingCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzCtnLinesProcessSampling_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }


        public DataTableAdapter FrzCtnProcessSampling_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzCtnProcessSampling_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }


        /*public FrzProcessSamplingCE FrzProcessSamplingById_S(FrzProcessSamplingCE filter)
        {
            FrzProcessSamplingCE obj = new FrzProcessSamplingCE();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.FrozenProductionRepository.FrzProcessSamplingById_S(filter);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }*/




        public List<FrzProcessSamplingCE> FrzCtnLinesProcessSampling_List(FrzProcessSamplingCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnLinesProcessSampling_List(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }



        public List<FrzProcessSamplingDetailCE> FrzProcessSamplingDetail_L_ByID(FrzProcessSamplingDetailCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzProcessSamplingDetail_L_ByID(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<FrzCtnLinesProcessCE> FrzCtnProcessSampling_ListPeriod(FrzProcessSamplingCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnProcessSampling_ListPeriod(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
