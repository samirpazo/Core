using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto.Agreement.Srp;
using SAPbobsCOM;
using System.Net.Http;
using System.Text;
using SunExpert.Framework.Encrypt;
using SunExpert.Helper.ExchangeRate;
using SunExpert.Helper.SAP;
using SunExpert.Security.Domain;
using SunExpert.Security.RepositoryInterface;
using SunExpert.Security.ServiceInterface;
using SAP = SAPbobsCOM;
using System.Threading.Tasks;
using System.Configuration;
using Newtonsoft.Json.Linq;
using System.Dynamic;

namespace SunExpert.Security.Service
{
    public partial class SecurityService : ISecurityService
    {

        private static readonly string SAP_COMPANY = ConfigurationManager.AppSettings["SAP_COMPANY"];
        private static readonly string SAP_SERVER = ConfigurationManager.AppSettings["SAP_SERVER"];

        #region SecUserSAP
        public SecUserSAPCE SecUserSAPCE(SecUserSAPCE obj)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                return uow.SecurityRepository.SecUserSAPCE(obj);
            }
        }

        public SecUserSAPCE SecUserSAPCEByUser(SecUserSAPCE obj)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                return uow.SecurityRepository.SecUserSAPCEByUser(obj);
            }
        }

        public async Task<bool> SecSAPChangePassword(SecUserSAPCE obj)
        {
            string sessionID = "";
            try
            {
                var userName = ConfigurationManager.AppSettings["SAP_USER"];
                var encryptedPassword = ConfigurationManager.AppSettings["SAP_PASSWORD"];
                var companyDB = ConfigurationManager.AppSettings["SAP_COMPANY"];

                this.SecSAPMustChangePassword(obj.UssUserCode);

                var loginPayload = new
                {
                    CompanyDB = companyDB,
                    UserName = userName,
                    Password = Encrypter.Decrypt(encryptedPassword)
                };

                var loginContent = new StringContent(JsonConvert.SerializeObject(loginPayload), Encoding.UTF8, "application/json");

                using (var httpClient = new HttpClient(new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                }))
                {
                    var loginResponse = await httpClient.PostAsync($"{SAP_SERVER}/Login/Login", loginContent);

                    if (!loginResponse.IsSuccessStatusCode)
                    {
                        var errorDetail = await loginResponse.Content.ReadAsStringAsync();
                        throw new Exception($"Error en la respuesta del login: {errorDetail}");
                    }

                    sessionID = await loginResponse.Content.ReadAsStringAsync();

                    // Actualización de Contraseña

                    var objUpdate = new
                    {
                        UserPassword = obj.UssPassword
                        // , ForcePassChange = "tYES"
                    };

                    var usersData = JsonConvert.SerializeObject(objUpdate, new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    });

                    var updateUrl = $"{SAP_SERVER}/Users/Users?UssUserID={obj.UssUserID}&sessionID={sessionID}";

                    var updateContent = new StringContent(usersData, Encoding.UTF8, "application/json");

                    var patchRequest = new HttpRequestMessage(new HttpMethod("PATCH"), updateUrl)
                    {
                        Content = updateContent
                    };

                    HttpResponseMessage response2 = await httpClient.SendAsync(patchRequest);
                    string responseContent = await response2.Content.ReadAsStringAsync();

                    return response2.IsSuccessStatusCode;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            //finally
            //{
            //    using (var clientSap = new HttpClient(new HttpClientHandler
            //    {
            //        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            //    }))
            //    {
            //        string apiUrl = $"{SAP_SERVER}/Logout/Logout?sessionID={sessionID}";
            //        var response3 = await clientSap.PostAsync(apiUrl, new StringContent(""));
            //        string json3 = await response3.Content.ReadAsStringAsync();
            //    }
            //}
        }
        public void SecSAPEnableUser(string userCode, string UssIP, int UsrUpdateID)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                uow.SecurityRepository.SecSAPEnableUser(userCode, UssIP, UsrUpdateID);
            }
        }
        public void ToggleUserSap(string userCode, string UssIP, string Locked, int UsrUpdateID)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                uow.SecurityRepository.ToggleUserSap(userCode, UssIP, Locked, UsrUpdateID);
            }
        }
        public void ToggleUser(SecUserSunExpertCE obj, int UsrUpdateID)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                uow.SecurityRepository.ToggleUser(obj, UsrUpdateID);
            }
        }
        public void SecSAPMustChangePassword(string userCode)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                uow.SecurityRepository.SecSAPMustChangePassword(userCode);
            }
        }
        public List<SecUserSAPCE> SecSAPList()
        {
            List<SecUserSAPCE> list;
            using (ISecurityUoW uow = GetUoWInstance())
            {
                list = uow.SecurityRepository.SecSAPList();
            }
            return list;
        }
        public List<SecUserListSAPCE> ListUsers()
        {
            List<SecUserListSAPCE> list;
            using (ISecurityUoW uow = GetUoWInstance())
            {
                list = uow.SecurityRepository.ListUsers();
            }
            return list;
        }
        public List<SecUserSAPCE> SecSAPListLocked()
        {
            List<SecUserSAPCE> list;
            using (ISecurityUoW uow = GetUoWInstance())
            {
                list = uow.SecurityRepository.SecSAPListLocked();
            }
            return list;
        }
        public SecUserSAP SecUserSAPUpdate(SecUserSAPCE obj, int usrUpdate)
        {
            //Verifica si las credenciales proporcionadas pueden ser asociadas.

            SecUserSAP usr = new SecUserSAP();
            usr.UsrID = obj.UsrID;
            usr.UssID = obj.UssID;
            usr.SecStatus = 0;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                uow.Attach(usr);
                uow.SaveChangesTransaction();
            }
            return usr;
        }
        public SecUserSAP SecUserSAPInsert(SecUserSAPCE obj, int usrCreate)
        {
            SecUserSAP usr = null;
            //Verifica si las credenciales proporcionadas pueden ser asociadas.
            if (SAPHelper.OpenConection(obj.UssUserCode, obj.UssPassword) == 0)
            {
                SAPHelper.CloseConection();

                SecSAP uss = new SecSAP();

                uss.UssPassword = Encrypter.Encrypt(obj.UssPassword);
                uss.UssUserCode = obj.UssUserCode;
                uss.UssDatabase = obj.UssDatabase;
                uss.UsrCreateID = usrCreate;
                usr = new SecUserSAP();
                usr.UsrID = obj.UsrID;
                usr.UssIsDefault = 1;

                usr.SecSAP = uss;
                uss.SecUserSAPs.Add(usr);

                using (ISecurityUoW uow = GetUoWInstance())
                {
                    try
                    {
                        uow.Add(uss);
                        uow.SaveChangesTransaction();

                    }
                    catch (Exception e)
                    {

                        throw e;
                    }
                }
            }
            else
                throw new Exception(SAPHelper.ErrorMessage);

            return usr;
        }

        public async Task<SecUserSAP> SecUserSAPInsert(SecUserSAPCE obj, int usrCreate, bool serviceLayer)
        {
            SecUserSAP usr = null;
            string sessionID = string.Empty;
            try
            {
                var objLogin = new
                {
                    CompanyDB = SAP_COMPANY,
                    UserName = obj.UssUserCode,
                    Password = obj.UssPassword
                };

                var jsonContentLogin = new StringContent(JsonConvert.SerializeObject(objLogin), Encoding.UTF8, "application/json");

                using (var clientSap = new HttpClient(new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                }))
                {

                    var loginResponse = await clientSap.PostAsync($"{SAP_SERVER}/Login/Login", jsonContentLogin);
                    if (!loginResponse.IsSuccessStatusCode)
                    {
                        string error = await loginResponse.Content.ReadAsStringAsync();
                        throw new Exception("Error en la respuesta del login: " + error);
                    }
                    sessionID = await loginResponse.Content.ReadAsStringAsync();
                }
            }
            catch (Exception ex)
            {
                throw ex; 
            }
            
            //Verifica si las credenciales proporcionadas pueden ser asociadas.
            if (!string.IsNullOrEmpty(sessionID))
            { 
                SecSAP uss = new SecSAP();

                uss.UssPassword = Encrypter.Encrypt(obj.UssPassword);
                uss.UssUserCode = obj.UssUserCode;
                uss.UssDatabase = obj.UssDatabase;
                uss.UsrCreateID = usrCreate;
                usr = new SecUserSAP();
                usr.UsrID = obj.UsrID;
                usr.UssIsDefault = 1;

                usr.SecSAP = uss;
                uss.SecUserSAPs.Add(usr);

                using (ISecurityUoW uow = GetUoWInstance())
                {
                    try
                    {
                        uow.Add(uss);
                        uow.SaveChangesTransaction();

                    }
                    catch (Exception e)
                    {

                    }
                }
            }
            else
            {
                throw new Exception(SAPHelper.ErrorMessage);

            }   
            return usr;  
        }

        #endregion

        #region SecExchangeRate
        public void SecExchangeRateUpdateSAP(DateTime rateDate, string html)
        {
            decimal rateUSD, rateEUR, rateLIB, rateMXN;
            ExchangeRateHelper.GetExchangeRate(rateDate, out rateUSD, out rateEUR, out rateLIB, out rateMXN, html);

            SecExchangeRateSaveSAP(rateDate, rateUSD, rateEUR, rateLIB, rateMXN);
        }
        public void SecExchangeRateSaveSAP(DateTime rateDate, decimal rateUSD, decimal rateEUR, decimal rateLIB, decimal rateMXN)
        {
            try
            {
                using (ISecurityUoW uow = GetUoWInstance())
                {
                    uow.SecurityRepository.SecExchangeRateCEBySaveSAP(rateDate, rateUSD, rateEUR, rateLIB, rateMXN);
                }
            }
            catch (Exception e)
            {
                throw new Exception("[Security][ExchangeRateSaveSAP] " + e.GetBaseException().Message);
            }
        }
        public async Task<dynamic> GetExchangeRate()
        {
            string apiKey = ConfigurationManager.AppSettings["API_KEY_EXCHANGE_RATE"];
            if (string.IsNullOrEmpty(apiKey))
                throw new Exception("API Key no configurada." );

            dynamic json = new ExpandoObject(); 

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

                // URLs de los tipos de cambio
                var urls = new
                {
                    USD = "http://api.decolecta.com/v1/tipo-cambio/sbs/average?currency=USD",//DOLAR
                    EUR = "http://api.decolecta.com/v1/tipo-cambio/sbs/average?currency=EUR",//EURO
                    GBP = "http://api.decolecta.com/v1/tipo-cambio/sbs/average?currency=GBP",//LIBRA
                    MXN = "http://api.decolecta.com/v1/tipo-cambio/sbs/average?currency=MXN" //P.MEXICANO
                };

                // Consultar y deserializar
                json.rateUSD = await GetSellPriceAsync(client, urls.USD);
                json.rateEUR = await GetSellPriceAsync(client, urls.EUR);
                json.rateLIB = await GetSellPriceAsync(client, urls.GBP);
                json.rateMXN = await GetSellPriceAsync(client, urls.MXN);                
                
            }
            
            return json;
        }
        private async Task<decimal> GetSellPriceAsync(HttpClient client, string url)
        {
            HttpResponseMessage response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Fallo al consultar {url}: {response.StatusCode}");

            string jsonResponse = await response.Content.ReadAsStringAsync();
            dynamic json = JsonConvert.DeserializeObject(jsonResponse);

            // ⚠️ Validar existencia del campo
            if (json.sell_price == null)
                throw new Exception($"No se encontró el campo 'sell_price' en la respuesta de {url}");

            return Convert.ToDecimal(json.sell_price);
        }
        #endregion
    }
}
