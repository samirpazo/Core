using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzPackingAssistanceLineOutProcess FrzPackingAssistanceLineOutProcess_Save(FrzPackingAssistanceLineOutProcess fas)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (fas.PaoID != 0)
                    {

                        uow.FrozenProductionRepository.Attach<FrzPackingAssistanceLineOutProcess>(fas);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPackingAssistanceLineOutProcess>(fas);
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

        public List<FrzPackingAssistanceLineOutProcess> FrzPackingAssistanceLineOutProcess_saveassistance(List<FrzPackingAssistanceLineOutProcess> listobj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (FrzPackingAssistanceLineOutProcess fas in listobj)
                    {
                        if (fas.PaoID != 0)
                        {

                            uow.FrozenProductionRepository.Attach<FrzPackingAssistanceLineOutProcess>(fas);
                        }
                        else
                        {
                            uow.FrozenProductionRepository.Add<FrzPackingAssistanceLineOutProcess>(fas);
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

        public List<FrzPackingAssistanceLineOutProcess> FrzPackingAssistanceLineOutProcess_savetransfer(List<FrzPackingAssistanceLineOutProcess> listobj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (FrzPackingAssistanceLineOutProcess fas in listobj)
                    {
                        if (fas.PaoID != 0)
                        {

                            uow.FrozenProductionRepository.Attach<FrzPackingAssistanceLineOutProcess>(fas);
                        }
                        else
                        {
                            uow.FrozenProductionRepository.Add<FrzPackingAssistanceLineOutProcess>(fas);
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
