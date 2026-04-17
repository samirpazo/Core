using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzObservationsPacking FrzObservationsPacking_Save(FrzObservationsPacking obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FopID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzObservationsPacking>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzObservationsPacking>(obj);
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

        public DataTableAdapter FrzObservationsPacking_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzObservationsPacking_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        public List<FrzObservationsPackingCE> FrzObservationsPacking_List(FrzObservationsPacking dr)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzObservationsPacking_List(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        }

    }
}
