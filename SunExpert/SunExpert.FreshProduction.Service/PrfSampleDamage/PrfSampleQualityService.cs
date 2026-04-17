using Microsoft.AspNet.SignalR.Client;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public List<PrfBrixDetailCE> PrfBrixDetail_ALL_L(int RcfID, int NtpIDForeman)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfBrixDetail_ALL_L(RcfID, NtpIDForeman);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public PrfSampleLotCE PrfSampleQuality_S(int RcfID, int NtpIDForeman, int isSample)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfSampleQuality_S(RcfID, NtpIDForeman, isSample);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public void PrfSampleQuality_saveFooter(PrfSampleQuality obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FreshProductionRepository.PrfSampleQuality_saveFooter(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public void PrfSampleQuality_save(PrfSampleQuality obj)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    PrfSampleLotCE exist = this.PrfSampleQuality_S(obj.RcfID, obj.NtpIDForeman, 0);
                    if (obj.SquID == 0)
                        if (exist.prfSampleQualityCE == null)
                        {
                            uow.FreshProductionRepository.Add<PrfSampleQuality>(obj);
                            //uow.FreshProductionRepository.PrfSampleQualityDamageHead_UpdateGroup(obj);
                        }
                        else
                        {
                            throw new InvalidOperationException("Ya tiene un registro de daño");
                        }

                    else
                    {

                        //uow.FreshProductionRepository.Attach<PrfSampleQualityDamage>(obj.PrfSampleQualityDamage);
                        uow.FreshProductionRepository.Attach<PrfSampleQualityDetail>(obj.PrfSampleQualityDetail);

                        obj.PrfSampleQualityDetail = null;
                        //obj.PrfSampleQualityDamage = null;
                        uow.FreshProductionRepository.Attach<PrfSampleQuality>(obj);


                    }
                    uow.SaveChangesTransaction();

                    this.PrfReceptionFreshTypeAlert_U(obj.RcfID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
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
            }
        }

        public void PrfReceptionFreshTypeAlert_U(int RcfID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FreshProductionRepository.PrfReceptionFreshTypeAlert_U(RcfID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public PrfSampleQuality PrfSampleQuality_Saveswitchv(PrfSampleQuality sq)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    sq = uow.FreshProductionRepository.PrfSampleQuality_Saveswitchv(sq);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return sq;
        }

        public PrfSampleQuality PrfSampleQuality_findSampleByRcfID(PrfSampleQuality sq)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    sq = uow.FreshProductionRepository.PrfSampleQuality_findSampleByRcfID(sq);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return sq;
        }

        #region Guardar los detalles de PrfSampleQualityDamage
        public PrfSampleQualityDamage PrfSampleQualityDamage_Save(PrfSampleQualityDamage obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SddID == 0)
                    {
                        uow.FreshProductionRepository.Add<PrfSampleQualityDamage>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Attach<PrfSampleQualityDamage>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }
        #endregion


        public PrfSampleQualityBrixCE PrfSampleQuality_saveObsBrix(PrfSampleQualityBrixCE sq)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    sq = uow.FreshProductionRepository.PrfSampleQuality_saveObsBrix(sq);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return sq;
        }
    }
}
