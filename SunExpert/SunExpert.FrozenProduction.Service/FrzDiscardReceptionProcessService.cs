using System;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzDiscardReceptionProcess FrzDiscardReceptionProcess_Save(FrzDiscardReceptionProcess obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DrpID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzDiscardReceptionProcess>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzDiscardReceptionProcess>(obj);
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
    }
}
