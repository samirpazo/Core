using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzPackingAssistanceLineInProcess FrzPackingAssistanceLineInProcess_Save(FrzPackingAssistanceLineInProcess fas)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (fas.PalID != 0)
                    {

                        uow.FrozenProductionRepository.Attach<FrzPackingAssistanceLineInProcess>(fas);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPackingAssistanceLineInProcess>(fas);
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

        public List<FrzPackingAssistanceLineInProcess> FrzPackingAssistanceLineInProcess_saveassistance(List<FrzPackingAssistanceLineInProcess> listobj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (FrzPackingAssistanceLineInProcess fas in listobj)
                    {
                        if (fas.PalID != 0)
                        {

                            uow.FrozenProductionRepository.Attach<FrzPackingAssistanceLineInProcess>(fas);
                        }
                        else
                        {
                            uow.FrozenProductionRepository.Add<FrzPackingAssistanceLineInProcess>(fas);
                        }
                    }
                    uow.SaveChangesTransaction();

                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                return listobj;
            }
        }

        public List<FrzPackingAssistanceLineInProcess> FrzPackingAssistanceLineInProcess_savetransfer(List<FrzPackingAssistanceLineInProcess> listobj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (FrzPackingAssistanceLineInProcess fas in listobj)
                    {
                        if (fas.PalID != 0)
                        {

                            uow.FrozenProductionRepository.Attach<FrzPackingAssistanceLineInProcess>(fas);
                        }
                        else
                        {
                            uow.FrozenProductionRepository.Add<FrzPackingAssistanceLineInProcess>(fas);
                        }

                    }
                    uow.SaveChangesTransaction();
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
