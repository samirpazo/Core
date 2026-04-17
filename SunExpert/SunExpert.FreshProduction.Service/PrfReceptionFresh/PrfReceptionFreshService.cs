using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        #region ValidatedReceptionFresh
        //Validated Documents Reception, Guia Cosecha
        private int PrfReceptionValidatedDocuments(int xFlag,
                                                   string xNumberHarvestGuide)
        {
            int resul;
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    resul = uow.FreshProductionRepository.PrfReceptionValidatedDocuments(xFlag,
                                                                                             xNumberHarvestGuide);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return resul;
        }

        //Validate if it is already assigned harvested cots to the crew
        private int PrfReceptionValidatedHarvestedCots(int xFlag,
                                                       string xHarvestNumberProgramming)
        {
            int resul;
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    resul = uow.FreshProductionRepository.PrfReceptionValidatedHarvestedCots(xFlag,
                                                                                                 xHarvestNumberProgramming);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return resul;
        }

        #endregion

        #region Reception Fresh - Paginated 

        public DataTableAdapter PrfReceptionFresh_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfReceptionFresh_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        #endregion

        #region Reception Fresh - Save
        public PrfReceptionFresh PrfReceptionFresh_I(PrfReceptionFresh obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.RcfID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfReceptionFresh>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfReceptionFresh>(obj);
                    }

                    uow.SaveChangesTransaction();

                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                //finally
                //{
                //    TechnicalAssistance.Service.TechnicalAssistanceService _technicalAssistanceService = new TechnicalAssistance.Service.TechnicalAssistanceService();
                //    TasConfigurationPriceExistsCE result = _technicalAssistanceService.TasConfigurationPrice_Exsists();

                //    if (result.xExists == 0 && result.msgemitalert == 1)
                //    {
                //        if (result.CpaNumberAlert <= result.msgquantityalert)
                //        {
                //            General.Service.GeneralService generalService = new General.Service.GeneralService();
                //            _technicalAssistanceService.TasConfigurationPriceAlert_Save(obj.UsrCreateID); //Guardar alerta
                //            generalService.GenSendMessage_WhatsApp(); //Enviar mensaje por WhatsApp 
                //        }
                //    }
                //}
            }
        }

        #endregion

        #region Reception Fresh - Gang
        public List<PrfReceptionFreshGangCE> PrfReceptionFreshGang_S(PrfReceptionFreshGangCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfReceptionFreshGang_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Reception Fresh - Transport
        public List<PrfReceptionFreshTransportCE> PrfReceptionFreshTransport_S(PrfReceptionFreshTransportCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfReceptionFreshTransport_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #region Reception Fresh - Driver
        public List<PrfReceptionFreshDriverCE> PrfReceptionFreshDriver_S(PrfReceptionFreshDriverCE obj)
        {
            List<PrfReceptionFreshDriverCE> list = new List<PrfReceptionFreshDriverCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfReceptionFreshDriver_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Reporte de Pesado
        public List<PrfReceptionFreshHeavyCE> PrfReceptionFreshHeavy_R(PrfReceptionFreshFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfReceptionFreshHeavy_R(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #region Reception Fresh - Derive Frozen
        public PrfReceptionFreshDeriveFrozen PrfReceptionFresh_DeriveFrozen(PrfReceptionFreshDeriveFrozen obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfReceptionFresh_DeriveFrozen(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Reception Fresh -  Otener guias que se han modificado
        public List<PrfReceptionFreshAnalysisGuideCE> TasReceptionFreshAnalysisGuide_L(PrfReceptionFreshFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.TasReceptionFreshAnalysisGuide_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Habilitar o deshabilitar  RcfID
        public List<PrfReceptionFreshCE> HabilitarLoteReceptionFresh(PrfReceptionFreshFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.HabilitarLoteReceptionFresh(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Reception Fresh - List Cantidad de Kilos 
        public List<PrfReceptionFreshKGCE> PrfReceptionFreshKG_L(PrfReceptionFreshFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfReceptionFreshKG_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Reception Fresh - Transfer
        public PrfReceptionFreshTransferCE TasReceptionFresh_Transfer(PrfReceptionFreshTransferCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RcfID != 0)
                    {
                        uow.FreshProductionRepository.TasReceptionFresh_Transfer(obj);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }
        #endregion

        /***************** CONGELADO **********************/

        #region Reception - List Cantidad de Kilos 
        public List<PrfReceptionFreshKGCE> FrzReceptionKG_L(PrfReceptionFreshFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.FrzReceptionKG_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        public PrfReceptionFreshCE PrfReceptionFresh_syncLot(PrfReceptionFreshCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfReceptionFresh_syncLot(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public DataTable PrfReportPagination(PrfReceptionFreshCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfReportPagination(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public void GenerateCorrelative_S(PrfReceptionFreshCorrelative obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FreshProductionRepository.GenerateCorrelative_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #region Recepcion Frescos Leyner
        public List<PrfReceptionFreshCE> PrfReceptionFresh_L(PrfReceptionFreshFilter flt)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfReceptionFresh_L(flt);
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
