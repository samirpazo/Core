using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzTemperatureHoursEthylene_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzTemperatureHoursEthylene_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<FrzTemperatureHoursEthylene> FrzTemperatureHoursEthylene_L(FrzTemperatureHoursEthylene obj)
        {
            List<FrzTemperatureHoursEthylene> list = new List<FrzTemperatureHoursEthylene>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzTemperatureHoursEthylene_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }

        public FrzTemperatureHoursEthylene FrzTemperatureHoursEthylene_Save(FrzTemperatureHoursEthylene obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TehID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzTemperatureHoursEthylene>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzTemperatureHoursEthylene>(obj);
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
