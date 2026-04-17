using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        #region Guardar
        public FrzConditioningRole FrzConditioningRole_Save(FrzConditioningRole obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CrlID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzConditioningRole>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzConditioningRole>(obj);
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
        #endregion

        #region Paginar
        public DataTableAdapter FrzConditioningRole_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzConditioningRole_P(dr);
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
        #endregion

        public List<FrzConditioningRoleCE> FrzConditioningRole_L(FrzConditioningRoleCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzConditioningRole_L(obj);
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
