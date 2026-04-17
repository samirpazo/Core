using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public List<FrzChamberPrePackingCE> FrzChamberPrePacking_Dispatch(FrzChamberPrePackingCE frz)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberPrePacking_Dispatch(frz);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public int FrzChamberDispatchByPicking_I(FrzChamberDispatchPickingCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in obj.ListPalletDispatch)
                    {
                        uow.FrozenProductionRepository.FrzChamberDispatchByPicking_I(item, obj);

                    }
                    //    uow.FrozenProductionRepository.FrzChamberDispatchByPicking_I_CB(obj);
                    //uow.FrozenProductionRepository.FrzChamberDispatchByPicking_I_CB(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                return 0;
            }
        }



    }
}
