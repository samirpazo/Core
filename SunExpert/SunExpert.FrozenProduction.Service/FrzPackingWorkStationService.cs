using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzPackingWorkStation_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingWorkStation_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public FrzPackingWorkStation FrzPackingWorkStation_Save(FrzPackingWorkStation fas)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (fas.PwsID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzPackingWorkStation>(fas);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPackingWorkStation>(fas);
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

        public List<FrzPackingWorkStationCE> FrzPackingWorkStation_L(FrzPackingWorkStation fas)
        {
            List<FrzPackingWorkStationCE> list = new List<FrzPackingWorkStationCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingWorkStation_L(fas);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
    }
}
