using Newtonsoft.Json;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Framework.Encrypt;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService
    {
        private static readonly string SAP_COMPANY = ConfigurationManager.AppSettings["SAP_COMPANY"];
        private static readonly string SAP_SERVER = ConfigurationManager.AppSettings["SAP_SERVER"];

        #region Paginación de orden de venta
        public DataTableAdapter ExtSaleOrder_P(DataTableRequest dtr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtSaleOrder_P(dtr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public DataTableAdapter ExtSaleOrder_POV(DataTableRequest dtr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtSaleOrder_POV(dtr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Paginacion de detalle de orden de venta
        public List<ExtSaleOrderDetailCE> ExtSaleOrderDetail_SearchByDocentry(ExtSaleOrderCE obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtSaleOrderDetail_SearchByDocentry(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        public ExtSaleOrderOVCE ExtSaleOrderDetail_OSByDocEntry(ExtSaleOrderOVCE obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtSaleOrderDetail_OSByDocEntry(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public List<ExtSaleOrderDefinitionCE> ExtSaleOrder_listSelected(ExtSaleOrderDefinitionCE obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtSaleOrder_listSelected(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<ExtSaleOrderDefinitionCE> ExtSaleOrder_listModalSearch(ExtSaleOrderDefinitionCE obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtSaleOrder_listModalSearch(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public ExtSaleOrderCE ExtSaleOrder_SearchForGuideByDocNum(ExtSaleOrderCE obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtSaleOrder_SearchForGuideByDocNum(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public string ExtSaleOrder_GetGuiaNumberByDocEntry(int docEntry)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtSaleOrder_GetGuiaNumberByDocEntry(docEntry);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public async Task<bool> ExtSaleOrder_save(ExtSaleOrderOVCE obj, SecUserSAPCE userSAP)
        {
            string sessionID = "";
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.BeginTransaction();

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

                    dynamic SalesOrder = new System.Dynamic.ExpandoObject();

                    SalesOrder.DocEntry = obj.DocEntry;

                    SalesOrder.U_SYP_MDMT = obj.U_SYP_MDMT;
                    SalesOrder.U_SYP_NGUIA = obj.U_SYP_NGUIA;
                    SalesOrder.U_SYP_MDFE = obj.U_SYP_MDFE;
                    SalesOrder.U_SYP_PNAVIERA = obj.U_SYP_PNAVIERA;

                    SalesOrder.U_SYP_FILTROS = obj.U_SYP_FILTROS;
                    SalesOrder.U_SYP_OL = obj.U_SYP_OL;
                    SalesOrder.U_SYP_ETA = obj.U_SYP_ETA;
                    SalesOrder.U_SYP_CAMPANA = obj.U_SYP_CAMPANA;
                    SalesOrder.U_SYP_CONTENEDOR = obj.U_SYP_CONTENEDOR;
                    SalesOrder.U_SYP_AREAPROD = obj.U_SYP_AREAPROD;
                    SalesOrder.U_SYP_DETQTYCAJA = obj.U_SYP_DETQTYCAJA;

                    SalesOrder.U_SYP_EMBARQUE = obj.U_SYP_EMBARQUE;

                    SalesOrder.U_SYP_BOOKING = obj.U_SYP_BOOKING;
                    SalesOrder.U_SYP_NAVIERA = obj.U_SYP_NAVIERA;
                    SalesOrder.U_SYP_NAVE = obj.U_SYP_NAVE;
                    SalesOrder.U_SYP_TEMPBL = obj.U_SYP_TEMPBL;
                    SalesOrder.U_SYP_VIAJE = obj.U_SYP_VIAJE;
                    SalesOrder.U_SYP_COMENTARIOS = obj.U_SYP_COMENTARIOS;
                    SalesOrder.U_SYP_CLIENTE = obj.U_SYP_CLIENTE;
                    SalesOrder.U_SYP_DUA = obj.U_SYP_DUA;
                    SalesOrder.U_SYP_COD_CERT = obj.U_SYP_COD_CERT;
                    SalesOrder.U_SYP_PTOEMBARQUE = obj.U_SYP_PTOEMBARQUE;
                    SalesOrder.U_SYP_PTODESTINO = obj.U_SYP_PTODESTINO;
                    SalesOrder.U_SYP_NROSOLDRAW = obj.U_SYP_NROSOLDRAW;
                    SalesOrder.U_SYP_NRORECHAZO = obj.U_SYP_NRORECHAZO;
                    SalesOrder.U_SYP_PADUANAS = obj.U_SYP_PADUANAS;
                    SalesOrder.U_SYP_PSUNSHINE = obj.U_SYP_PSUNSHINE;
                    SalesOrder.U_SYP_PSENASA = obj.U_SYP_PSENASA;
                    SalesOrder.U_SYP_PAPHIS = obj.U_SYP_PAPHIS;

                    SalesOrder.U_SYP_PNETO = obj.U_SYP_PNETO;
                    SalesOrder.U_SYP_PBRUTO = obj.U_SYP_PBRUTO;

                    SalesOrder.U_SUN_PALLET1 = obj.U_SUN_PALLET1;
                    SalesOrder.U_SUN_PALLET2 = obj.U_SUN_PALLET2;
                    SalesOrder.U_SUN_TERMO1 = obj.U_SUN_TERMO1;
                    SalesOrder.U_SUN_TERMO2 = obj.U_SUN_TERMO2;

                    SalesOrder.U_SYP_FGUIA = obj.U_SYP_FGUIA;

                    SalesOrder.U_SYP_TCAJAS = obj.U_SYP_TCAJAS;

                    SalesOrder.U_SUN_TIEMPOTRANSITO = obj.U_SUN_TIEMPOTRANSITO;

                    SalesOrder.U_SYP_NPEDIDO = obj.U_SYP_NPEDIDO;

                    SalesOrder.U_SUN_HUMIDITY = obj.U_SUN_HUMIDITY;
                    SalesOrder.U_SUN_VENTILATION = obj.U_SUN_VENTILATION;
                    SalesOrder.U_SUN_ATMOSPHERE = obj.U_SUN_ATMOSPHERE;
                    SalesOrder.U_SUN_OXYGEN = obj.U_SUN_OXYGEN;
                    SalesOrder.U_SUN_DIOXIDE = obj.U_SUN_DIOXIDE;
                    SalesOrder.U_SUN_BRAND = obj.U_SUN_BRAND;
                    SalesOrder.U_SUN_PLAPROCESADORA = obj.U_SUN_PLAPROCESADORA;

                    SalesOrder.U_SYP_MDRT = obj.U_SYP_MDRT;
                    SalesOrder.U_SYP_MDNT = obj.U_SYP_MDNT;
                    SalesOrder.U_SYP_MDFN = obj.U_SYP_MDFN;
                    SalesOrder.U_SYP_MDFC = obj.U_SYP_MDFC;
                    SalesOrder.U_SYP_MDVN = obj.U_SYP_MDVN;
                    SalesOrder.U_SYP_MDVC = obj.U_SYP_MDVC;
                    SalesOrder.U_SYP_MDVT = obj.U_SYP_MDVT;

                    SalesOrder.U_SYP_ALMOL = obj.U_SYP_ALMOL;
                    SalesOrder.U_SYP_DIROL = obj.U_SYP_DIROL;
                    SalesOrder.U_SYP_RUCOL = obj.U_SYP_RUCOL;
                    SalesOrder.U_SYP_Constancia = obj.U_SYP_Constancia;
                    SalesOrder.U_SUN_DIRDESPACHO = obj.U_SUN_DIRDESPACHO;
                    SalesOrder.U_SUN_NAME_DRIVER = obj.U_SUN_NAME_DRIVER;
                    SalesOrder.U_SUN_LASTNAME_DRIVER = obj.U_SUN_LASTNAME_DRIVER;
                    SalesOrder.U_SUN_PTOP_U = obj.U_SUN_PTOP_U;
                    SalesOrder.U_SUN_PTOLL_U = obj.U_SUN_PTOLL_U;
                    SalesOrder.U_SUN_CODEST = obj.U_SUN_CODEST;
                    SalesOrder.U_SUN_POTHERS = obj.U_SUN_POTHERS;
                    SalesOrder.U_SUN_SAFETY_KIT = obj.U_SUN_SAFETY_KIT;


                    string Url = $"{SAP_SERVER}/Orders/Update?sessionID={sessionID}";

                    using (var handler = new HttpClientHandler())
                    {
                        handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                        using (HttpClient client_sap = new HttpClient(handler))
                        {
                            client_sap.DefaultRequestHeaders.Add("Accept", "application/json");
                            var jsonContent = JsonConvert.SerializeObject(SalesOrder, Formatting.Indented);
                            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                            var request = new HttpRequestMessage(new HttpMethod("PATCH"), Url)
                            {
                                Content = content
                            };

                            HttpResponseMessage response = await client_sap.SendAsync(request);

                            string responseData = await response.Content.ReadAsStringAsync();
                            if (response.IsSuccessStatusCode)
                            {
                                var responseObj = JsonConvert.DeserializeObject<dynamic>(responseData);
                                //JObject jsonObj = JObject.Parse(responseObj);
                                //int DocEntry = jsonObj["DocEntry"].Value<int>();
                                //obj.DocEntry = DocEntry;
                            }
                            else
                            {
                                throw new Exception(responseData);
                            }
                        }
                    }

                    uow.Commit();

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
