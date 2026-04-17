using Newtonsoft.Json;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Framework.Encrypt;
using SunExpert.Helper.SAP;
using SunExpert.Logger;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public List<PrfClosePallet> PrfClosePallet_L(PrfClosePalletFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfClosePallet_L(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<bool> PrfClosePallet_S(PrfClosePalletSFilter obj, SecUserSAPCE userSAP)
        {
            string sessionID = SAPSessionHelper.GetValidSession(userSAP.UssUserCode, Encrypter.Decrypt(userSAP.UssPassword), SAP_SERVER, SAP_COMPANY);

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    using (var clientSap = new HttpClient(new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                    }))
                    {
                        string apiUrl2 = $"{SAP_SERVER}/ProductionOrders/ProductionOrders2?AbsoluteEntry={obj.DocEntry}&sessionID={sessionID}";
                        string jsonData = JsonConvert.SerializeObject(obj, new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore
                        });

                        var jsonContent3 = new StringContent(jsonData, Encoding.UTF8, "application/json");

                        var patchRequest = new HttpRequestMessage(new HttpMethod("PATCH"), apiUrl2)
                        {
                            Content = jsonContent3
                        };

                        HttpResponseMessage response2 = await clientSap.SendAsync(patchRequest);
                        string responseContent = await response2.Content.ReadAsStringAsync();
                    }

                    uow.Commit();

                    return true;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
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
        }
    }
}
