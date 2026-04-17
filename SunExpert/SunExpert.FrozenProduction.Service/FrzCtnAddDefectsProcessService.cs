using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using System;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzCtnAddDefectsProcess FrzCtnAddDefectsProcess_Save(FrzCtnAddDefectsProcess obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.AdpID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzCtnAddDefectsProcess>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzCtnAddDefectsProcess>(obj);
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
