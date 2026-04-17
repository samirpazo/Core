using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzPackingArmedPallet_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingArmedPallet_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public FrzPackingArmedPallet FrzPackingArmedPallet_Save(FrzPackingArmedPallet pap)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    int delete = 0;//cuando  ingresa a update es por que voy a eliminar el pallet
                    if (pap.PapID != 0)
                    {
                        var list = pap.palletDetails;

                        pap.palletDetails = null;

                        uow.FrozenProductionRepository.Attach<FrzPackingArmedPallet>(pap);
                        delete = 1;
                        foreach (var item in list)
                        {
                            item.PapID = pap.PapID;
                            if (item.PadID == 0)
                            {
                                uow.FrozenProductionRepository.Add(item);
                            }
                            else
                            {
                                uow.FrozenProductionRepository.Attach(item);
                            }
                        }
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPackingArmedPallet>(pap);
                    }
                    uow.SaveChangesTransaction();


                    foreach (var item in pap.palletDetails)
                    {
                        if (item.PxdIDs != null)
                        {
                            var TotalBoxs = item.TotalBoxs.Split(',');
                            var PxdIDs = item.PxdIDs.Split(',');
                            for (int i = 0; i < PxdIDs.Length; i++)
                            {
                                uow.FrozenProductionRepository.frzUpdateArmedBoxDetail(Convert.ToInt32(PxdIDs[i]), Convert.ToInt32(TotalBoxs[i]), delete);
                            }
                        }
                    }


                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                return pap;
            }
        }



        public List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_List(FrzPackingArmedPalletCE dr)
        {
            List<FrzPackingArmedPalletCE> list = new List<FrzPackingArmedPalletCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    list = uow.FrozenProductionRepository.FrzPackingArmedPallet_List(dr);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                return list;
            }
        }

        public List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_GetQr(FrzPackingArmedPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {

                try
                {

                    return uow.FrozenProductionRepository.FrzPackingArmedPallet_GetQr(obj);

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_Send_GetQr(FrzPackingArmedPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {

                try
                {

                    return uow.FrozenProductionRepository.FrzPackingArmedPallet_Send_GetQr(obj);

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

        }

        public List<FrzPackingArmedPalletCE> FrzPackingArmedPalletDetail_LD(FrzPackingArmedPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {

                try
                {

                    return uow.FrozenProductionRepository.FrzPackingArmedPalletDetail_LD(obj);

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

        }

        public int FrzPackingArmedPallet_G(FrzPackingArmedPalletCE obj)
        //public FrzPackingArmedPalletCE FrzPackingArmedPallet_G(FrzPackingArmedPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in obj.List)
                    {
                        uow.FrozenProductionRepository.FrzPackingArmedPallet_G(item, obj.CumID.Value, obj.NumberBoxes.Value, obj.TypePacking.Value, obj.WeightNetBoxes.Value, obj.UsrUpdateID.Value, obj.UsrCreateID.Value, obj.TypeCultive.Value, obj.VrtID.Value, obj.PalletGroupIDDetail);
                        //uow.FrozenProductionRepository.FrzPackingArmedPallet_G( obj);

                    }

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                return 0;
            }
        }

        public List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_CodeGroupPallet(FrzPackingArmedPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {

                try
                {

                    return uow.FrozenProductionRepository.FrzPackingArmedPallet_CodeGroupPallet(obj);

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

        }

        public List<GenCampaignAreaCE> FrzPackingArmedPallet_getCampaignArea(FrzPackingArmedPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPackingArmedPallet_getCampaignArea(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
