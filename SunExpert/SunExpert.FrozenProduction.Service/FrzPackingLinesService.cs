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
        public DataTableAdapter FrzPackingLines_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingLines_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public FrzPackingLines FrzPackingLines_Save(FrzPackingLines fas)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (fas.PklID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzPackingLines>(fas);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPackingLines>(fas);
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

        public List<FrzPackingLinesCE> FrzPackingLines_L(FrzPackingLines fas)
        {
            List<FrzPackingLinesCE> list = new List<FrzPackingLinesCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingLines_L(fas);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<FrzPackingLinesCE> FrzPackingLines_L_Active(FrzPackingLines fas)
        {
            List<FrzPackingLinesCE> list = new List<FrzPackingLinesCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingLines_L_Active(fas);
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
