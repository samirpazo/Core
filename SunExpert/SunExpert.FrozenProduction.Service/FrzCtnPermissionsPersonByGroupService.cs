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
        public DataTableAdapter FrzCtnPermissionsPersonByGroup_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzCtnPermissionsPersonByGroup_P(dr);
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


        public FrzCtnPermissionsPersonByGroup FrzCtnPermissionsPersonByGroup_Save(FrzCtnPermissionsPersonByGroup obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PpgID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzCtnPermissionsPersonByGroup>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzCtnPermissionsPersonByGroup>(obj);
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


        public List<FrzCtnPermissionsPersonByGroupCE> FrzCtnGroupsInProduction_L(FrzCtnPermissionsPersonByGroupCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnGroupsInProduction_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<FrzCtnPermissionsPersonByGroupCE> FrzCtnPermissionsPersonByGroup_List(FrzCtnPermissionsPersonByGroup obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnPermissionsPersonByGroup_List(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public void FrzCtnPermissionsPersonByGroupMobile_Save(FrzCtnPermissionsPersonByGroupSaveMobile usr)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FrozenProductionRepository.FrzCtnPermissionsPersonByGroupMobile_Save(usr);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<FrzCtnPermissionsRankingCE> FrzCtnPermissionsPersonByGroup_Ranking(FrzCtnPermissionsRankingFilter filter)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnPermissionsPersonByGroup_Ranking(filter);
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
