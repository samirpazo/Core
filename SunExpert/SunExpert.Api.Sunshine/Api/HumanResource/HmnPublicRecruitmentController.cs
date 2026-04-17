using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using Newtonsoft.Json.Linq;
using SunExpert.General.Domain;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Request;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnPublicRecruitment")]
    public class HmnPublicRecruitmentController : BaseApiController
    {
        IHumanResourceService _service;
        IGeneralService _generalService;

        public HmnPublicRecruitmentController(IHumanResourceService service, IGeneralService generalService)
        {
            _service = service;
            _generalService = generalService;
        }

        #region Save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnPublicRecruitment_Save([FromBody] HmnPublicRecruitment obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj = _service.HmnPublicRecruitment_Save(obj);
                        return Ok(obj);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Public Save
        [AllowAnonymous]
        [HttpPost]
        [Route("public-save")]
        public IHttpActionResult HmnPublicRecruitment_PublicSave([FromBody] HmnPublicRecruitmentPublicSaveRequest req)
        {
            try
            {
                var obj = req?.Item;
                var recaptchaToken = req?.RecaptchaToken;

                if (obj == null)
                    return BadRequest("Datos inválidos");

                if (string.IsNullOrWhiteSpace(recaptchaToken))
                    return BadRequest("Validación reCAPTCHA requerida");

                string recaptchaMessage;
                if (!VerifyRecaptcha(recaptchaToken, out recaptchaMessage))
                    return BadRequest(recaptchaMessage);

                if (obj.MrcID <= 0)
                    return BadRequest("Convocatoria inválida");

                obj.PrsDocumentNumber = (obj.PrsDocumentNumber ?? string.Empty).Trim();
                obj.NtpName = (obj.NtpName ?? string.Empty).Trim();
                obj.NtpPaternalSurname = (obj.NtpPaternalSurname ?? string.Empty).Trim();
                obj.NtpMaternalSurname = (obj.NtpMaternalSurname ?? string.Empty).Trim();
                obj.PpnNumberPhone = (obj.PpnNumberPhone ?? string.Empty).Trim();
                obj.PemEmail = (obj.PemEmail ?? string.Empty).Trim();
                obj.PadAddress = (obj.PadAddress ?? string.Empty).Trim();
                obj.PositionIDsJSON = string.IsNullOrWhiteSpace(obj.PositionIDsJSON) ? "[]" : obj.PositionIDsJSON;

                if (obj.PrsDocumentNumber.Length != 8)
                    return BadRequest("DNI inválido");

                if (string.IsNullOrWhiteSpace(obj.NtpName)
                    || string.IsNullOrWhiteSpace(obj.NtpPaternalSurname)
                    || string.IsNullOrWhiteSpace(obj.NtpMaternalSurname)
                    || string.IsNullOrWhiteSpace(obj.PpnNumberPhone)
                    || string.IsNullOrWhiteSpace(obj.PemEmail)
                    || string.IsNullOrWhiteSpace(obj.PadAddress))
                    return BadRequest("Datos obligatorios incompletos");

                obj.PmaStatus = 1;
                obj.SecStatus = 1;
                obj.UsrCreateID = 1000;

                obj = _service.HmnPublicRecruitment_Save(obj);
                return Ok(obj);
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Verify Recaptcha
        [AllowAnonymous]
        [HttpPost]
        [Route("verify-recaptcha")]
        public IHttpActionResult HmnPublicRecruitment_VerifyRecaptcha([FromBody] HmnPublicRecruitmentRecaptchaVerifyRequest req)
        {
            try
            {
                var recaptchaToken = req?.RecaptchaToken;

                if (string.IsNullOrWhiteSpace(recaptchaToken))
                    return BadRequest("Validación reCAPTCHA requerida");

                string recaptchaMessage;
                bool ok = VerifyRecaptcha(recaptchaToken, out recaptchaMessage);
                if (!ok)
                    return BadRequest(recaptchaMessage);

                return Ok(new
                {
                    Success = true,
                    Message = "reCAPTCHA válido"
                });
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Pagination
        [HttpPost]
        [Route("paginate")]
        public IHttpActionResult HmnPublicRecruitment_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                     int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                     if (usrCurrent == requestID)
                     {
                        var result = _service.HmnPublicRecruitment_P(dtr);
                        return Ok(result);
                     }
                     return BadRequest("Credenciales Incorrectas");
                }
                return BadRequest("Datos nulos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region List
        [HttpPost]
        [Route("list")]
          public IHttpActionResult HmnPublicRecruitment_L(int requestID, int? MrcID = null)
        {
            try
            {
                 int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                 if (usrCurrent == requestID)
                 {
                          var result = _service.HmnPublicRecruitment_L(MrcID);
                    return Ok(result);
                 }
                 return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        private bool VerifyRecaptcha(string recaptchaToken, out string message)
        {
            message = "Validación reCAPTCHA incorrecta";

            var parameter = _generalService.GenParameter_Search(new GenParameterFilter
            {
                PrmName = "RecaptchaSecretKey"
            });

            var secretKey = (parameter?.PrmValue ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(secretKey))
            {
                secretKey = (ConfigurationManager.AppSettings["RecaptchaSecretKey"] ?? string.Empty).Trim();
            }

            if (string.IsNullOrWhiteSpace(secretKey))
            {
                message = "No se encontró la configuración de RecaptchaSecretKey";
                return false;
            }

            using (var client = new HttpClient())
            {
                var values = new Dictionary<string, string>
                {
                    { "secret", secretKey },
                    { "response", recaptchaToken }
                };

                var content = new FormUrlEncodedContent(values);
                var response = client.PostAsync("https://www.google.com/recaptcha/api/siteverify", content).Result;
                var responseString = response.Content.ReadAsStringAsync().Result;
                var result = JObject.Parse(responseString);

                if (result.Value<bool?>("success") == true)
                {
                    message = string.Empty;
                    return true;
                }

                string errorCodes = string.Empty;
                if (result["error-codes"] != null)
                {
                    if (result["error-codes"].Type == JTokenType.Array)
                        errorCodes = string.Join(",", result["error-codes"].Values<string>());
                    else
                        errorCodes = result["error-codes"].ToString();
                }

                message = string.IsNullOrWhiteSpace(errorCodes)
                    ? "No se pudo validar el reCAPTCHA"
                    : $"No se pudo validar el reCAPTCHA: {errorCodes}";
                return false;
            }
        }
    }
}