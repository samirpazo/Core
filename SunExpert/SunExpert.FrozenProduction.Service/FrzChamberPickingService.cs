using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public Boolean FrzChamberPicking_Save(List<FrzChamberPrePackingDetail> objs)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in objs)
                    {
                        if (item.CpdID != 0)
                        {
                            uow.FrozenProductionRepository.Attach<FrzChamberPrePackingDetail>(item);
                        }
                        else
                        {
                            uow.FrozenProductionRepository.Add<FrzChamberPrePackingDetail>(item);
                        }
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                    return false;
                }

                return true;
            }
        }

        public FrzChamberPrePackingCE FrzChamberPicking_GetDetailList(FrzChamberPrePackingCE obj)
        {


            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FrozenProductionRepository.FrzChamberPicking_GetDetailList(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return obj;
        }

        public List<FrzChamberIncomePalletDetailCE> FrzChamberPicking_GetDispatched(FrzChamberIncomePalletCE obj)
        {
            List<FrzChamberIncomePalletDetailCE> detail = new List<FrzChamberIncomePalletDetailCE>();

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    detail = uow.FrozenProductionRepository.FrzChamberPicking_GetDispatched(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return detail;
        }
    }
}
