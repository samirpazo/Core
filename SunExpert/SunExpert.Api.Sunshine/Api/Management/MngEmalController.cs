using SunExpert.Management.Domain.Customize;
using SunExpert.Management.ServiceInterface;
using System;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.Management
{
    [RoutePrefix("api/email2")]
    //[Authorize]
    public class MngEmailController : BaseApiController
    {
        private readonly IManagementService _mangementService;

        public MngEmailController(IManagementService mangementService)
        {
            _mangementService = mangementService;
        }


        [HttpPost]
        [Route("sendEmail2")]
        public IHttpActionResult SendEmail(MngEmailCE request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest("Los datos del correo son requeridos");
                }

                if (string.IsNullOrEmpty(request.EmailTo))
                {
                    return BadRequest("El destinatario es requerido");
                }

                if (string.IsNullOrEmpty(request.Subject))
                {
                    return BadRequest("El asunto es requerido");
                }

                if (string.IsNullOrEmpty(request.BodyMail))
                {
                    return BadRequest("El contenido del correo es requerido");
                }

                bool result = _mangementService.SendWebFormEmail(
                    request.Subject,
                    request.BodyMail,
                    request.EmailTo,
                    request.AttachmentBytes,
                    request.NameFile
                );

                if (result)
                {
                    return Ok(new { success = true, message = "Correo enviado correctamente" });
                }
                else
                {
                    return BadRequest("Error al enviar el correo");
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al procesar la solicitud: {ex.Message}");
            }
        }
    }
}