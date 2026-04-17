using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public List<FrzPackingLinesProcessResponsible> FrzPackingLinesProcessResponsible_Save(List<FrzPackingLinesProcessResponsible> list)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in list)
                    {
                        if (item.PprID == 0)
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

                return list;
            }
        }


        public List<FrzPackingLinesProcessResponsibleCE> FrzPackingLinesProcessResponsible_L(FrzPackingLinesProcessResponsible obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPackingLinesProcessResponsible_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
