using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzPackingAssistanceWorkStation FrzPackingAssistanceWorkStation_Save(FrzPackingAssistanceWorkStation fas)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (fas.PawID != 0)
                    {

                        uow.FrozenProductionRepository.Attach<FrzPackingAssistanceWorkStation>(fas);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPackingAssistanceWorkStation>(fas);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                return fas;
            }
        }

        public List<FrzPackingAssistanceWorkStation> FrzPackingAssistanceWorkStation_saveassistance(List<FrzPackingAssistanceWorkStation> listobj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (FrzPackingAssistanceWorkStation fas in listobj)
                    {
                        if (fas.PawID != 0)
                        {

                            uow.FrozenProductionRepository.Attach<FrzPackingAssistanceWorkStation>(fas);
                        }
                        else
                        {
                            uow.FrozenProductionRepository.Add<FrzPackingAssistanceWorkStation>(fas);
                        }
                        uow.SaveChangesTransaction();
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                return listobj;
            }
        }
    }
}
