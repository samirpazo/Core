using Microsoft.AspNet.SignalR.Client;
using SunExpert.Framework.Encrypt;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using Newtonsoft.Json;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;
using System.Dynamic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        private static readonly string SAP_COMPANY = ConfigurationManager.AppSettings["SAP_COMPANY"];
        private static readonly string SAP_SERVER = ConfigurationManager.AppSettings["SAP_SERVER"];

        public DataTableAdapter TasAdvanceProducer_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasAdvanceProducer_P(dt);
                    return list;
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }

        public TasAdvanceProducerCE TasAdvanceProducer_ById(TasAdvanceProducerFilter flt)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasAdvanceProducer_ById(flt);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public TasAdvanceProducer TasAdvanceProducer_Save(TasAdvanceProducer obj)
        {
            List<SecApprovalCircuitCE> listC = new List<SecApprovalCircuitCE>();
            SecAlertCE alert = null;

            try
            {
                using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
                {
                    if (obj.AdpID != 0)
                    {
                        var AdvanceProducerDetail = obj.AdvanceProducerDetail; // Guardar hijos en variables temporales
                        obj.AdvanceProducerDetail = null;  // Desconectar hijos para que EF no intente relacionarlos en Attach

                        var AdvanceProducerFarmLot = obj.AdvanceProducerFarmLot; // Guardar hijos en variables temporales
                        obj.AdvanceProducerFarmLot = null;  // Desconectar hijos para que EF no intente relacionarlos en Attach

                        ouw.TechnicalAssistanceRepository.Attach<TasAdvanceProducer>(obj); // Attach una sola vez el padre

                        // --- Negotiation Companies ---
                        if (AdvanceProducerDetail != null)
                        {
                            foreach (var item in AdvanceProducerDetail)
                            {
                                item.AdpID = obj.AdpID;

                                if (item.ApdID != 0)
                                    ouw.TechnicalAssistanceRepository.Attach<TasAdvanceProducerDetail>(item);
                                else
                                    ouw.TechnicalAssistanceRepository.Add<TasAdvanceProducerDetail>(item);
                            }
                        }


                        if (AdvanceProducerFarmLot != null)
                        {
                            foreach (var item in AdvanceProducerFarmLot)
                            {
                                item.AdpID = obj.AdpID;

                                if (item.ApfID != 0)
                                    ouw.TechnicalAssistanceRepository.Attach<TasAdvanceProducerFarmLot>(item);
                                else
                                    ouw.TechnicalAssistanceRepository.Add<TasAdvanceProducerFarmLot>(item);
                            }
                        }

                    }
                    else
                    {
                        ouw.TechnicalAssistanceRepository.Add<TasAdvanceProducer>(obj);
                    }

                    ouw.SaveChangesTransaction();

                    int accID = obj.AccID ?? 0;

                    if (obj.AdpStatus == 4 || obj.AdpStatus == 3)
                    {
                        if (listC.Count == 0 && accID == 0)
                        {
                            ouw.TechnicalAssistanceRepository.TasApprovalTransactionApproved(
                                new SecApprovalTransactionCE
                                {
                                    TypeApproval = 3,
                                    DocEntry = obj.AdpID,
                                    AtsObservation = "",
                                    DocumentNumber = obj.AdpDocumentNumber,
                                    AtsStatus = 0,
                                    UsrIDTrigger = obj.UsrCreateID,
                                    UsrCreateID = obj.UsrCreateID,
                                    AccID = null,
                                    UsrUpdateID = obj.UsrCreateID
                                });
                        }
                        else if (listC.Count == 1 || accID != 0)
                        {
                            alert = ouw.TechnicalAssistanceRepository.TasApprovalTransactionApproved(
                                new SecApprovalTransactionCE
                                {
                                    TypeApproval = 3,
                                    DocEntry = obj.AdpID,
                                    AtsObservation = "",
                                    DocumentNumber = obj.AdpDocumentNumber,
                                    AtsStatus = 0,
                                    UsrIDTrigger = obj.UsrCreateID,
                                    UsrCreateID = obj.UsrCreateID,
                                    UsrUpdateID = obj.UsrCreateID,
                                    AccID = accID
                                });
                        }
                    }

                    return obj;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw new Exception(ex.Message);
            }
            finally
            {
                // Notificación SignalR
                if (alert != null && (int)alert.PstID != 0)
                {
                    var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                    var hub = connection.CreateHubProxy("notification");
                    connection.Start().Wait();
                    hub.Invoke("SendMessageGroup", new
                    {
                        Name = "Solicitud Adelanto Productor",
                        Body = "Documento: " + obj.AdpDocumentNumber,
                        Link = ConfigurationManager.AppSettings["APP_URL"]
                    }, (int)alert.PstID);
                }
            }
        }

        public List<SecUserCE> TasRequirementPermit_ListUser(TasRequirementPermitCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasRequirementPermit_ListUser(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<SecApprovalCircuitCE> TasAdvanceProducer_GetCircuits(SecApprovalTransactionCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    var circuits = uow.TechnicalAssistanceRepository.TasAdvanceProducer_GetCircuits(
                        new SecApprovalTransactionCE
                        {
                            TypeApproval = obj.TypeApproval,
                            UsrIDTrigger = obj.UsrCreateID,
                            DocEntry = obj.DocEntry
                        });

                    return circuits;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<TasAgriculturalFarmResponsibleCollectingCE> TasAdvanceProducerResponsibles_L(int FltID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasAdvanceProducerResponsibles_L(FltID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<TasAdvanceProducerAttachment> TasAdvanceProducerAttachment_SaveList(List<TasAdvanceProducerAttachment> list)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var obj in list)
                    {
                        if (obj.AdpID != 0)
                            uow.TechnicalAssistanceRepository.Attach<TasAdvanceProducerAttachment>(obj);
                        else
                            uow.TechnicalAssistanceRepository.Add<TasAdvanceProducerAttachment>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw; // mejor usar solo throw para mantener stack trace
                }

                return list; // devuelve la lista completa
            }
        }

        public List<TasAdvanceProducerAttachmentCE> TasAdvanceProducerAttachment_P(int AdpID)
        {

            List<TasAdvanceProducerAttachmentCE> list = new List<TasAdvanceProducerAttachmentCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasAdvanceProducerAttachment_P(AdpID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }


        public DataTableAdapter TasAdvanceProducerFarmLot_P(DataTableRequest dt, int AdpID)

        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasAdvanceProducerFarmLot_P(dt,AdpID);
                    return list;
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }

        public async Task<bool> TasAdvanceProducer_SyncSAP(int AdpID, SecUserSAPCE userSAP, int requestID)
        {
            string sessionID = "";

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    // Obteniendo session ID para Service Layer
                    var objLogin = new
                    {
                        CompanyDB = SAP_COMPANY,
                        UserName = userSAP.UssUserCode,
                        Password = Encrypter.Decrypt(userSAP.UssPassword)
                    };

                    var jsonContent_login = new StringContent(JsonConvert.SerializeObject(objLogin), Encoding.UTF8, "application/json");

                    using (var client_sap = new HttpClient(new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                    }))
                    {
                        var loginResponse = await client_sap.PostAsync($"{SAP_SERVER}/Login/Login", jsonContent_login);
                        if (!loginResponse.IsSuccessStatusCode)
                        {
                            string error = await loginResponse.Content.ReadAsStringAsync();
                            throw new Exception("Error en la respuesta del login: " + error);
                        }
                        sessionID = await loginResponse.Content.ReadAsStringAsync();
                    }

                    // Get Advance Producer Header
                    var header = uow.TechnicalAssistanceRepository.TasAdvanceProducer_ById(new TasAdvanceProducerFilter { AdpID = AdpID, UsrID = requestID });
                    if (header == null) throw new Exception("Adelanto no encontrado.");

                    string docCurrency = header.TypeCurrencyName;

                    // Get FarmLots using existing Stored Procedure call
                    var dtLots = uow.TechnicalAssistanceRepository.TasAdvanceProducerFarmLot_P(new DataTableRequest { length = 9999, start = 0 }, AdpID);
                    var lotsListJSON = JsonConvert.SerializeObject(dtLots.data);
                    var lotsList = JsonConvert.DeserializeObject<List<dynamic>>(lotsListJSON);

                    // Get Details
                    var dtDetails = uow.TechnicalAssistanceRepository.TasAdvanceProducerDetail_P(new DataTableRequest { length = 9999, start = 0 }, AdpID);
                    var detailsListJSON = JsonConvert.SerializeObject(dtDetails.data);
                    var detailsList = JsonConvert.DeserializeObject<List<dynamic>>(detailsListJSON);

                    if (lotsList == null || detailsList == null) throw new Exception("Error obteniendo detalles o fundos.");

                    DateTime periodDate = header.ApplicationDate != null ? header.ApplicationDate : DateTime.Now;

                    // El productor ahora se define en la cabecera
                    var data = uow.TechnicalAssistanceRepository.TasAdvanceProducer_ByProducer(Convert.ToString(header.PrdCardCode));

                    dynamic oOrderPurchaseSAP = new ExpandoObject();
                    oOrderPurchaseSAP.DocumentLines = new List<dynamic>();

                    oOrderPurchaseSAP.CardCode = data != null ? data.PrdCardCode : Convert.ToString(header.PrdCardCode);
                    oOrderPurchaseSAP.DocCurrency = docCurrency;
                    oOrderPurchaseSAP.DocDueDate = periodDate;
                    oOrderPurchaseSAP.DocDate = periodDate;
                    oOrderPurchaseSAP.TaxDate = periodDate;

                    oOrderPurchaseSAP.Comments = "Generado desde Adelanto de Insumo Nro. " + AdpID.ToString();
                    oOrderPurchaseSAP.U_SYP_NPEDIDO = AdpID.ToString();

                    foreach (var det in detailsList)
                    {
                        dynamic linea = new ExpandoObject();
                        linea.ItemCode = Convert.ToString(det.ArtCode);
                        linea.Quantity = Convert.ToDouble(det.Quantity);
                        linea.UnitPrice = Convert.ToDouble(det.UnitPrice);

                        oOrderPurchaseSAP.DocumentLines.Add(linea);
                    }

                    dynamic OutSAP = new ExpandoObject();

                    // Envío POST por HttpClient
                    using (var clientSap = new HttpClient(new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                    }))
                    {
                        string apiUrl = $"{SAP_SERVER}/Orders/Orders";
                        string jsonData = JsonConvert.SerializeObject(oOrderPurchaseSAP);
                        var jsonContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                        var requestUrl = $"{apiUrl}?sessionID={Uri.EscapeDataString(sessionID)}";

                        HttpResponseMessage response = await clientSap.PostAsync(requestUrl, jsonContent);
                        string responseContent = await response.Content.ReadAsStringAsync();

                        if (response.IsSuccessStatusCode)
                        {
                            OutSAP = JsonConvert.DeserializeObject<ExpandoObject>(responseContent);
                        }
                        else
                        {
                            throw new Exception(responseContent);
                        }
                        
                    }

                    if (OutSAP == null)
                    {
                        throw new Exception("Error al enviar los datos a SAP. Verifique la conexión o los datos enviados.");
                    }
                    else
                    {
                        TasAdvanceProducer objUpdate = new TasAdvanceProducer();
                        // Copiamos todos los campos de la cabecera para no perder datos en el Attach
                        objUpdate.AdpID = AdpID;
                        objUpdate.PrdID = header.PrdID;
                        objUpdate.FltID = header.FltID;
                        objUpdate.CmaID = header.CmaID;
                        objUpdate.AreID = header.AreID ?? 0;
                        objUpdate.AdpDocumentNumber = header.AdpDocumentNumber;
                        objUpdate.AdpJustification = header.AdpJustification;
                        objUpdate.ApplicationDate = header.ApplicationDate;
                        objUpdate.TypeAdvance = header.TypeAdvance ?? 0;
                        objUpdate.AccID = header.AccID;
                        objUpdate.PrdCardCodeRc = header.PrdCardCodeRc;
                        objUpdate.Observation = header.Observation;
                        objUpdate.TypeCurrency = header.TypeCurrency;
                        objUpdate.UsrCreateID = header.UsrCreateID;
                        objUpdate.SecStatus = header.SecStatus;

                        // Solo cambiamos el estado
                        objUpdate.AdpStatus = (byte)5;
                        objUpdate.DocNumSAP = OutSAP.DocNum.ToString();
                        objUpdate.DocDateSAP = OutSAP.DocDate;

                        uow.TechnicalAssistanceRepository.Attach<TasAdvanceProducer>(objUpdate);
                        uow.SaveChangesTransaction();
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
