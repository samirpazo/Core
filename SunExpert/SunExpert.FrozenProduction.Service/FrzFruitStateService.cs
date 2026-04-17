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
        public DataTableAdapter FrzFruitState_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzFruitState_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }


        public List<FrzFruitStateCE> FrzFruitState_L(int TypeCultive)
        {
            List<FrzFruitStateCE> list;

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzFruitState_L(TypeCultive);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return list;
        }


        public FrzFruitState FrzFruitState_Save(FrzFruitState obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FtsID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzFruitState>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzFruitState>(obj);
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
