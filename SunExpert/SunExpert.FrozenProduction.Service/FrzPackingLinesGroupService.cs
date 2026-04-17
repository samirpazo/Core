using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        /*public FrzPackingLinesGroup FrzPackingLinesGroup_Save(FrzPackingLinesGroup obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PlgID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzPackingLinesGroup>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPackingLinesGroup>(obj);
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

        }*/

        public FrzPackingLinesGroup FrzPackingLinesGroup_Save(FrzPackingLinesGroupDetailCE obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in obj.FrzPackingLinesGroup)
                    {

                        if (item.PlgID == 0)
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

                return obj.FrzPackingLinesGroup.FirstOrDefault();
            }
        }


        public List<FrzPackingLinesGroupCE> FrzPackingLinesGroup_L(FrzPackingLinesGroupCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPackingLinesGroup_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }



        public int FrzPackingLinesGroupStatus_U(FrzPackingLinesGroupCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in obj.List)
                    {
                        uow.FrozenProductionRepository.FrzPackingLinesGroupStatus_U(item, obj.PlpID, obj.UsrCreateID, obj.UsrUpdateID.Value);
                    }
                    return 0;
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
