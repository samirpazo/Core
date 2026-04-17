using System;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzPackingLoss FrzPackingLoss_save(FrzPackingLoss obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FplID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzPackingLoss>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPackingLoss>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                return obj;
            }
        }
    }
}
