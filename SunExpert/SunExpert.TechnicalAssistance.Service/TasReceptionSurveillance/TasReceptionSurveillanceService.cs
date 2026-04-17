using System;
using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {

        #region ValidatedReceptionSurveillance
        //Validated Documents Reception, Guia Cosecha
        private int TasReceptionValidatedDocuments(int xFlag,
                                                   string xNumberHarvestGuide)
        {
            int resul;
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {

                    resul = uow.TechnicalAssistanceRepository.TasReceptionValidatedDocuments(xFlag,
                                                                                             xNumberHarvestGuide);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return resul;
        }

        //Validate if it is already assigned harvested cots to the crew
        private int TasReceptionValidatedHarvestedCots(int xFlag,
                                                       string xHarvestNumberProgramming)
        {
            int resul;
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {

                    resul = uow.TechnicalAssistanceRepository.TasReceptionValidatedHarvestedCots(xFlag,
                                                                                                 xHarvestNumberProgramming);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return resul;
        }

        #endregion

        #region Reception Surveillance - Paginated 

        public DataTableAdapter TasReceptionSurveillance_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasReceptionSurveillance_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public DataTable TasReceptionSurveillance_R(TasReceptionSurveillanceFilter obj)
        {
            DataTable dt = new DataTable();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.TechnicalAssistanceRepository.TasReceptionSurveillance_R(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }

        #endregion

        #region Reception Surveillance - Save
        public TasReceptionSurveillance TasReceptionSurveillance_I(TasReceptionSurveillance obj)
        {
            //TasReceptionSurveillance resul = new TasReceptionSurveillance();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                //int vHarvestedCotsQuantity = TasReceptionValidatedHarvestedCots(2, obj.cHarvestNumberProgramming);
                //obj.cHarvestedCotsQuantity = vHarvestedCotsQuantity;

                //try
                //{
                if (obj.RcsID != 0)
                {
                    uow.TechnicalAssistanceRepository.Attach<TasReceptionSurveillance>(obj);
                }
                else
                {

                    //if (TasReceptionValidatedDocuments(1, obj.cNumberHarvestGuide) > 0) //Valida Nro de Cosecha no se Duplique
                    //{ 
                    //    throw new Exception("Nro. Guia de Cosecha ya existe."); 

                    //}
                    ////else if(vHarvestedCotsQuantity == 0) //Valida que se haya asignado Jabas Cosechadas a las Cuadrillas.
                    ////{ 
                    ////    throw new Exception("Debe asignar Cant. de Jabas Cosechadas a las Cuadrillas asignadas."); 
                    ////}
                    //else {

                    //uow.TechnicalAssistanceRepository.TasReceptionSurveillance_I(obj);
                    //}

                    if (obj.RcsID == 0 && obj.SecStatus == 0)
                    {
                        throw new Exception("Error, aun no existe recepcion para esta programacion.");
                    }

                    uow.TechnicalAssistanceRepository.Add<TasReceptionSurveillance>(obj);
                }

                uow.SaveChangesTransaction();

                return obj;

                //}
                //catch (Exception ex)
                //{

                //    LogHelper.Log(LogTarget.File, ex);
                //    //throw ex.GetBaseException();
                //}
                //finally
                //{

                //    TasConfigurationPriceExistsCE result = TasConfigurationPrice_Exsists();

                //    if(result == null)
                //    {
                //        throw new Exception("Error, No se ha configurado el envio de mensaje por WhatsApp. Contacte con el Área de Sistemas.");
                //    }

                //    if(result.xExists == 0 && result.msgemitalert == 1)
                //    {
                //        if(result.CpaNumberAlert <= result.msgquantityalert)
                //        {
                //            General.Service.GeneralService generalService = new General.Service.GeneralService();
                //            TasConfigurationPriceAlert_Save(obj.UsrCreateID); //Guardar alerta
                //            generalService.GenSendMessage_WhatsApp(); //Enviar mensaje por WhatsApp
                //            //System.Diagnostics.Process.Start(@"\\172.16.1.10\Sistemas\SunExpert\Alertas\sendmessagepagos.bat"); //enviar mensaje de texto
                //            //System.Diagnostics.Process.Start(@"C: \Users\ipanta\Desktop\sendmessagepagos.bat"); //enviar mensaje de texto

                //        }
                //    }

                //if(result.xExists == 0 && result.CpaNumberAlert == 0) //SOLO SE EJECUTARA SI ESQUE AUN NO HAY ALERTAS REGISTRADAS
                //{


                //}
                //}
            }
        }

        #endregion

        #region Reception Surveillance - Gang
        public List<TasReceptionSurveillanceGangCE> TasReceptionSurveillanceGang_S(TasReceptionSurveillanceGangCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasReceptionSurveillanceGang_S(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public List<TasReceptionSurveillanceGangCE> ListReceptionSurveillanceGang(int HvsID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.ListReceptionSurveillanceGang(HvsID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }


        #endregion

        #region Reception Surveillance - Transport
        public List<TasReceptionSurveillanceTransportCE> TasReceptionSurveillanceTransport_S(TasReceptionSurveillanceTransportCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasReceptionSurveillanceTransport_S(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        #endregion

        #region Reception Surveillance - Driver
        public List<TasReceptionSurveillanceDriverCE> TasReceptionSurveillanceDriver_S(TasReceptionSurveillanceDriverCE obj)
        {
            List<TasReceptionSurveillanceDriverCE> list = new List<TasReceptionSurveillanceDriverCE>();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasReceptionSurveillanceDriver_S(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Reception Surveillance - TasReceptionSurveillance_CertGlobal
        public bool TasReceptionSurveillance_CertGlobal(int FltID)
        {
            bool resul;
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    resul = uow.TechnicalAssistanceRepository.TasReceptionSurveillance_CertGlobal(FltID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return resul;
        }
        #endregion

        #region Reception Surveillance - TasReceptionSurveillance_CertRainForest
        public bool TasReceptionSurveillance_CertRainForest(int FltID)
        {
            bool resul;
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    resul = uow.TechnicalAssistanceRepository.TasReceptionSurveillance_CertRainForest(FltID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return resul;
        }
        #endregion
    }
}
