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
        public List<FrzDamageFlawCultiveCE> FrzDamageFlawCultive_L(FrzDamageFlawCultiveCE obj)
        {
            List<FrzDamageFlawCultiveCE> list = new List<FrzDamageFlawCultiveCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzDamageFlawCultive_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return list;
        }
        public DataTableAdapter FrzDamageFlawCultive_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzDamageFlawCultive_P(dr);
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


        public FrzDamageFlawCultive FrzDamageFlawCultive_Save(FrzDamageFlawCultive obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DfcID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzDamageFlawCultive>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzDamageFlawCultive>(obj);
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
