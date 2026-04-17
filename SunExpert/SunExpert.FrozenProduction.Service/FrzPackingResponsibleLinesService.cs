using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzPackingLinesOutProcess FrzPackingResponsibleLines_Save(FrzPackingLinesOutProcess obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    var list = obj.FrzPackingResponsibleLinesDetail;

                    foreach (var item in list)
                    {
                        //item.PlpID = obj.PlpID;
                        if (item.PrlID == 0)
                        {
                            uow.FrozenProductionRepository.Add(item);
                        }
                        else
                        {
                            uow.FrozenProductionRepository.Attach(item);

                        }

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


        public List<FrzPackingResponsibleLinesDetailCE> FrzPackingResponsibleLines_L(FrzPackingResponsibleLinesDetailCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPackingResponsibleLines_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<FrzPackingResponsibleLinesCE> FrzPackingResponsibleLinesDetail_L(FrzPackingResponsibleLinesCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPackingResponsibleLinesDetail_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public FrzPackingResponsibleLinesCE FrzPackingResponsibleLinesDetail_I(FrzPackingResponsibleLinesCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPackingResponsibleLinesDetail_I(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<FrzPackingResponsibleLinesCE> FrzPackingResponsibleLinesDetail_LR(FrzPackingResponsibleLinesCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPackingResponsibleLinesDetail_LR(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public FrzPackingResponsibleLinesCE FrzPackingResponsibleLinesDetail_U(FrzPackingResponsibleLinesCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPackingResponsibleLinesDetail_U(obj);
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
