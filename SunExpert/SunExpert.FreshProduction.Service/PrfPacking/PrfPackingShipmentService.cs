using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        #region Packing Shipment - Paginated 

        public DataTableAdapter PrfPackingShipment_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfPackingShipment_P(dr);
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

        #region Packing Shipment - Save
        public PrfPalletPrePacking PrfPackingShipment_Save(PrfPalletPrePacking obj)
        {
            List<PrfPalletPrePacking> result = new List<PrfPalletPrePacking>();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    List<PrfPalletPrePackingDetail> itemsDetail = obj.itemsDetail;
                    obj.itemsDetail = null;

                    if (obj.PckID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfPalletPrePacking>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfPalletPrePacking>(obj);
                    }

                    if (itemsDetail != null)
                    {
                        foreach (var detail in itemsDetail)
                        {
                            detail.PckID = obj.PckID;

                            if (detail.PppID == 0)
                            {
                                uow.FreshProductionRepository.Add(detail);
                            }
                            else
                            {
                                uow.FreshProductionRepository.Attach(detail);
                            }
                        }
                    }

                    uow.SaveChangesTransaction();

                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        #endregion



        #region Packing - Generated PrePacking Senasa
        public List<PrfSenasa41CE> PrfPackingPreSenasaGenerated_R(PrfPackingPreSenasaGeneratedCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfPackingPreSenasaGenerated_R(obj);
                }
                catch (Exception ex)
                {

                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Packing List
        #region Packing Shipment - Paginated 

        public DataTableAdapter PrfPackingList_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfPackingList_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public void PrfPackingList_U_DocStatus(PrfPalletPrePackingCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    uow.FreshProductionRepository.PrfPackingList_U_DocStatus(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Packing - Generated PrePacking
        public List<PrfPackingPreGeneratedCE> PrfPackingPreGenerated_R(int PckID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    List<PrfPackingPreGeneratedCE> list = uow.FreshProductionRepository.PrfPackingPreGenerated_R(PckID);

                    return list;
                }
                catch (Exception ex)
                {

                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        public void PrfPacking_UOrdID(int PckID, int requestID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FreshProductionRepository.PrfPacking_UOrdID(PckID, requestID);
                    return;
                }
                catch (Exception ex)
                {

                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #region Packing List - Update Position Pallet
        public PrfPalletPrePackingDetail PrfPackingListPosition_U(PrfPalletPrePackingDetail obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.PppID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfPalletPrePackingDetail>(obj);
                    }

                    uow.SaveChangesTransaction();

                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public PrfPalletPrePackingDetail PrfPackingListPositionMassive_U(List<PrfPalletPrePackingDetail> obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    uow.FreshProductionRepository.PrfPackingListPositionMassive_U(obj);
                    return obj[0];

                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        #endregion

        #endregion

        #region Packing - trazabilidad pallet
        public PrfTraceabilityEuropaCE PrfPackingTraceability_S(int PltID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    PrfTraceabilityEuropaCE list = uow.FreshProductionRepository.PrfPackingTraceability_S(PltID);

                    return list;
                }
                catch (Exception ex)
                {

                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region update prepackingdetail
        public int PrfPalletPrePackingDetail_U(PrfPalletPrePackingDetailCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    int r = uow.FreshProductionRepository.PrfPalletPrePackingDetail_U(obj);

                    return r;
                }
                catch (Exception ex)
                {

                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Packing - getPrePackingList
        public List<PrfPackingShipmentCE> getPrePackingList(PrfPackingShipmentCE filter)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    List<PrfPackingShipmentCE> list = uow.FreshProductionRepository.getPrePackingList(filter);

                    return list;
                }
                catch (Exception ex)
                {

                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
    }
}
