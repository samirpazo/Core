using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;
using SunExpert.Api.Sunshine.App_Start.Jobs;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api/whatsapp")]
    public class SendMessageController : BaseApiController
    {

        #region Parameters
        IGeneralService _generalService;
        IHumanResourceService _humanResourceService;
        #endregion

        #region Constructor
        public SendMessageController(IGeneralService generalService, IHumanResourceService humanResourceService)
        {
            _generalService = generalService;
            _humanResourceService = humanResourceService;
        }
        #endregion


        #region Send Message - Enviar mensahe de whatsapp
        [HttpPost]
        [Route("sendmessage")]
        public IHttpActionResult GenSendMessage_WhatsApp(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _generalService.GenSendMessage_WhatsApp();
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
                return BadRequest(e.Message);

            }
        }
        #endregion

        #region WhatsApp - Paginacion
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult GenWhatsApp_P([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _generalService.GenWhatsApp_P(dtr);
                        return Ok(dta);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);

            }

        }
        #endregion

        #region WhatsApp - Save

        [HttpPost]
        [Route("save")]
        public IHttpActionResult GenWhatsApp_Save([FromBody] GenWhatsApp obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_generalService.GenWhatsApp_Save(obj));
                }
                else { return BadRequest("Credenciales Incorrectas"); }

            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }


        }
        #endregion

        [HttpPost]
        [Route("send-template-meta")]
        public IHttpActionResult SendTemplateMeta([FromBody] GenWhatsAppTemplateSendCE payload, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                if (payload == null || payload.applicants == null || payload.applicants.Count == 0)
                    return BadRequest("No hay postulantes seleccionados para enviar");

                var wppToken = _generalService.GenParameter_Search(new GenParameterFilter
                {
                    PrmName = "WhatsAppMetaToken"
                });
                var token = (wppToken?.PrmValue ?? string.Empty).Trim();

                var wppPhoneNumberId = _generalService.GenParameter_Search(new GenParameterFilter
                {
                    PrmName = "WhatsAppMetaPhoneNumberId"
                });
                var phoneNumberId = (wppPhoneNumberId?.PrmValue ?? string.Empty).Trim();

                if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(phoneNumberId))
                    return BadRequest("Falta configurar WhatsAppMetaToken o WhatsAppMetaPhoneNumberId en AppSettings");

                string templateName = string.IsNullOrWhiteSpace(payload.templateName)
                    ? "hola_acercate"
                    : payload.templateName.Trim();
                string languageCode = string.IsNullOrWhiteSpace(payload.languageCode)
                    ? "es_PE"
                    : payload.languageCode.Trim();

                int queued = 0;
                int failed = 0;
                var errors = new List<object>();

                foreach (var applicant in payload.applicants)
                {
                    var to = NormalizePhoneNumber(applicant?.phoneNumber);
                    if (string.IsNullOrWhiteSpace(to))
                    {
                        failed++;
                        errors.Add(new { phone = applicant?.phoneNumber, error = "Teléfono inválido" });
                        continue;
                    }

                    if (applicant == null || applicant.pmaID <= 0 || applicant.mrcID <= 0)
                    {
                        failed++;
                        errors.Add(new { phone = to, error = "Falta pmaID o mrcID" });
                        continue;
                    }

                    WhatsAppTemplateMetaSendJob.Enqueue(new WhatsAppTemplateMetaSendJobArgs
                    {
                        PmaID = applicant.pmaID,
                        MrcID = applicant.mrcID,
                        UsrCreateID = usrCurrent,
                        To = to,
                        TemplateName = templateName,
                        LanguageCode = languageCode,
                        DateText = payload.dateText,
                        TimeText = payload.timeText,
                        PersonName = applicant.personName,
                        Positions = applicant.positions
                    });

                    queued++;
                }

                return Ok(new
                {
                    success = failed == 0,
                    sent = queued,
                    failed,
                    queued,
                    errors
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }

        private static string NormalizePhoneNumber(string rawPhone)
        {
            if (string.IsNullOrWhiteSpace(rawPhone))
                return null;

            var digits = new string(rawPhone.Where(char.IsDigit).ToArray());
            if (string.IsNullOrWhiteSpace(digits))
                return null;

            if (digits.Length == 9)
                return "51" + digits;

            if (digits.Length == 11 && digits.StartsWith("51"))
                return digits;

            return digits.Length >= 10 ? digits : null;
        }
    }
}