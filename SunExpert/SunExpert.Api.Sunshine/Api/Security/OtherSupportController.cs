using System;
using System.Configuration;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Numeric;
using SunExpert.Helper.ExchangeRate;
using SunExpert.Security.Domain;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Security
{
    [Authorize]
    public class OtherSupportController : BaseApiController
    {
        private ISecurityService _securityService;

        public OtherSupportController(ISecurityService securityService)
        {
            _securityService = securityService;
        }
        [HttpPost]
        [Route("api/othersupport/userlist")]
        public IHttpActionResult ListLocked(int requestID, SecUserCE usr)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)

                        return Ok(_securityService.SecUserCEListByOtherApplication(usr));

                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        [HttpPost]
        [Route("api/othersupport/changepassword")]
        public IHttpActionResult List(int requestID, SecUserCE usr)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _securityService.SecUserCEByOtherApplication(usr);
                        return Ok();
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        [HttpPost]
        [Route("api/othersupport/exchangeratelist")]
        public async Task<IHttpActionResult> ExchangeRateListAsync(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        string html = "";
                        using (HttpClient client = new HttpClient())
                        {
                            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

                            HttpResponseMessage response = await client.GetAsync("https://www.sbs.gob.pe/app/pp/SISTIP_PORTAL/Paginas/Publicacion/TipoCambioPromedio.aspx");
                            if (response.IsSuccessStatusCode)
                            {
                                html = await response.Content.ReadAsStringAsync();
                            }
                            else
                            {
                                // Handle non-success status codes
                                throw new HttpRequestException($"Request failed with status code {response.StatusCode}");
                            }
                        }

                        decimal rateUSD, rateEUR, rateLIB, rateMXN;
                        ExchangeRateHelper.GetExchangeRate(DateTime.Now, out rateUSD, out rateEUR, out rateLIB, out rateMXN, html);
                        return Ok(new { RateUSD = rateUSD, RateEUR = rateEUR, RateLIB = rateLIB, RateMXN = rateMXN });
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        [HttpPost]
        [Route("api/othersupport/exchangeratelistApi")]
        public async Task<IHttpActionResult> ExchangeRateListApi(int requestID)
        {
            try
            {
                if (requestID <= 0)
                    return Ok(new { success = false, message = "Parámetro inválido." });

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return Ok(new { success = false, message = "Usuario no autorizado." });


                dynamic json = await _securityService.GetExchangeRate();
                // Consultar y deserializar
                decimal rateUSD = Convert.ToDecimal(json.rateUSD);               
                decimal rateEUR = Convert.ToDecimal(json.rateEUR);
                decimal rateLIB = Convert.ToDecimal(json.rateLIB);
                decimal rateMXN = Convert.ToDecimal(json.rateMXN);

                return Ok(new
                {
                    success = true,
                    RateUSD = rateUSD,
                    RateEUR = rateEUR,
                    RateLIB = rateLIB,
                    RateMXN = rateMXN
                });
                
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }       

        [HttpPost]
        [Route("api/othersupport/exchangeratesaveApi")]
        public async Task<IHttpActionResult> ExchangeRateSaveApi(int requestID, DateTime date)
        {
            try
            {
                if (requestID <= 0)
                    return BadRequest("Credenciales incorrectas.");

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return BadRequest("Credenciales incorrectas.");


                dynamic json = await _securityService.GetExchangeRate();
                // Consultar y deserializar
                decimal rateUSD = Convert.ToDecimal(json.rateUSD);
                decimal rateEUR = Convert.ToDecimal(json.rateEUR);
                decimal rateLIB = Convert.ToDecimal(json.rateLIB);
                decimal rateMXN = Convert.ToDecimal(json.rateMXN);

                _securityService.SecExchangeRateSaveSAP(date, rateUSD, rateEUR, rateLIB, rateMXN);
                return Ok();
               
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
    
        [HttpPost]
        [Route("api/othersupport/exchangeratesave")]
        public async Task<IHttpActionResult> ExchangeRateSaveAsync(int requestID, DateTime date)
        {
            try
            {
                if (requestID > 0 && date != null)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        string html = "";
                        using (HttpClient client = new HttpClient())
                        {
                            HttpResponseMessage response = await client.GetAsync("https://www.sbs.gob.pe/app/pp/SISTIP_PORTAL/Paginas/Publicacion/TipoCambioPromedio.aspx");
                            html = await response.Content.ReadAsStringAsync();

                        }

                        _securityService.SecExchangeRateUpdateSAP(date, html);
                        return Ok();
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
    }
}