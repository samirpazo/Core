using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.AspNet.SignalR.Client;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public PrfBrix PrfBrix_save(PrfBrix obj)
        {
            PrfBrix mrs = new PrfBrix();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.BrxID != 0)
                    {
                        //List<PrfBrixColorDetail> details = obj.DataBrixColorDetail;
                        List<PrfBrixDetail> DataBrixDetail = obj.DataBrixDetail;

                        //obj.DataBrixColorDetail = null;
                        obj.DataBrixDetail = null;

                        uow.FreshProductionRepository.Attach(obj);

                        //if (details != null)
                        //{
                        //    for (int i = 0; i < details.Count; i++)
                        //    {
                        //        details[i].BrxID = obj.BrxID;
                        //        uow.FreshProductionRepository.Attach(details[i]);
                        //    }
                        //}

                        if (DataBrixDetail != null)
                        {
                            for (int i = 0; i < DataBrixDetail.Count; i++)
                            {
                                DataBrixDetail[i].BrxID = obj.BrxID;

                                if (DataBrixDetail[i].BrdID == 0)
                                {
                                    uow.FreshProductionRepository.Add(DataBrixDetail[i]);
                                }
                                else
                                {
                                    uow.FreshProductionRepository.Attach(DataBrixDetail[i]);
                                }
                            }
                        }

                        uow.FreshProductionRepository.Attach<PrfBrix>(obj);
                    }
                    else uow.FreshProductionRepository.Add<PrfBrix>(obj);

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                finally
                {
                    var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                    var hub = connection.CreateHubProxy("notification");
                    connection.Start().Wait();
                    hub.Invoke("SendMessageSendDamage",
                        "updateWaitingsenddamage"
                        );
                }
                return mrs;
            }
        }

        public List<PrfBrixCE> PrfBrixColorVariety_L(int VrtID)
        {
            List<PrfBrixCE> list = new List<PrfBrixCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfBrixColorVariety_L(VrtID);
                    return list;
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
            }
        }


        #region Brix - Cargar Guia de Cosecha
        public List<PrfWeighedByBatchGuideCE> PrBrixGuide_L(PrfWeighedByBatchFilter obj)
        {
            List<PrfWeighedByBatchGuideCE> list = new List<PrfWeighedByBatchGuideCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrBrixGuide_L(obj);
                    return list;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion


        public PrfBrix PrfBrixGetByForeman_L(int rcfID, int ntpIDForeman)
        {
            PrfBrix obj = new PrfBrix();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.FreshProductionRepository.PrfBrixGetByForeman_L(rcfID, ntpIDForeman);
                    return obj;
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
            }
        }
    }
}
