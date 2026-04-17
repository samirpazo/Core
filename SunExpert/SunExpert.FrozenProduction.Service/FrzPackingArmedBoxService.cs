using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzPackingArmedBox FrzPackingArmedBox_Save(FrzPackingArmedBox obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PaxID != 0)
                    {
                        var list = obj.boxDetails;

                        obj.boxDetails = null;

                        uow.FrozenProductionRepository.Attach<FrzPackingArmedBox>(obj);

                        foreach (var item in list)
                        {
                            item.PaxID = obj.PaxID;
                            if (item.PxdID == 0)
                            {
                                uow.FrozenProductionRepository.Add(item);
                            }
                            else
                            {
                                uow.FrozenProductionRepository.Attach(item);
                            }
                        }
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPackingArmedBox>(obj);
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

        public List<FrzPackingArmedBoxCE> FrzPackingArmedBox_list(FrzPackingArmedBoxCE obj)
        {
            List<FrzPackingArmedBoxCE> list = new List<FrzPackingArmedBoxCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingArmedBox_list(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<FrzPackingArmedBoxCE> FrzPackingArmedBox_ListPeriods(FrzPackingArmedBoxCE obj)
        {
            List<FrzPackingArmedBoxCE> list = new List<FrzPackingArmedBoxCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingArmedBox_ListPeriods(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
    }
}
