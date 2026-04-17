using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzChamberPrePacking FrzChamberPrePacking_Save(FrzChamberPrePacking fas)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (fas.CppID != 0)
                    {
                        if (fas.ListPackingDetails != null)
                        {
                            uow.FrozenProductionRepository.Attach<FrzChamberPrePackingDetail>(fas.ListPackingDetails);
                            uow.FrozenProductionRepository.Attach<FrzPrePackingTypesCultive>(fas.FrzTypesCultive);
                            uow.FrozenProductionRepository.Attach<FrzPrePackingTypesCut>(fas.FrzTypesCut);
                            uow.FrozenProductionRepository.Attach<FrzPrePackingTypesPacking>(fas.FrzTypesPacking);
                            uow.FrozenProductionRepository.Attach<FrzChamberPrePackingCustomers>(fas.ListClient);
                        }
                        uow.FrozenProductionRepository.Attach<FrzChamberPrePacking>(fas);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzChamberPrePacking>(fas);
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

        public List<FrzChamberPrePackingCE> FrzChamberPrePacking_List(FrzChamberPrePackingCE frz)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberPrePacking_List(frz);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTableAdapter FrzChamberPrePacking_RPTEX(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzChamberPrePacking_RPTEX(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        public List<FrzChamberPrePackingDetailCE> FrzChamberPrePackingDetail_List(FrzChamberPrePackingDetailCE frz)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberPrePackingDetail_List(frz);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public List<FrzChamberPrePackingDetailCE> ResumenDetail_List(FrzChamberPrePackingCE frz)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.ResumenDetail_List(frz);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public FrzChamberIncomePalletCE FrzChamberPrePackingDetail_Agrupar(FrzChamberIncomePalletCE frz)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    //foreach(var item in frz)
                    //{
                    uow.FrozenProductionRepository.FrzChamberPrePackingDetail_Agrupar(frz);
                    foreach (var item in frz.palletDetailCEs)
                    {
                        item.ChgID = frz.ChgID;
                        uow.FrozenProductionRepository.FrzChamberPrePackingDetail_AgruparDetail(item);
                    }
                    //}
                    return frz;
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<GenCampaignAreaCE> FrzChamberPrePacking_GetCampaigns(FrzChamberIncomePalletCE frz)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberPrePacking_GetCampaigns(frz);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public List<FrzChamberPrePackingCE> FrzChamberPrePacking_ListPicking(FrzChamberPrePackingCE frz)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberPrePacking_ListPicking(frz);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<FrzChamberPrePackingCE> FrzChamberPrePacking_ListPickingDispatch(FrzChamberPrePackingCE frz)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberPrePacking_ListPickingDispatch(frz);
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
