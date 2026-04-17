using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.Service;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api/push-notifications")]
    public class PushNotificationController : BaseApiController
    {
        private readonly IGeneralService _generalService;

        public PushNotificationController(IGeneralService generalService)
        {
            _generalService = generalService;
        }

        /// <summary>
        /// Registrar token de push notification
        /// </summary>
        [HttpPost]
        [Route("register")]
        public IHttpActionResult RegisterPushToken(PushNotification obj, int requestID)
        {
            try
            {
                if (requestID <= 0)
                    return BadRequest("ID de solicitud inválido");

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                // Validaciones básicas
                if (string.IsNullOrEmpty(obj.PushToken))
                    return BadRequest("Token de push notification es requerido");

                if (string.IsNullOrEmpty(obj.DNI))
                    return BadRequest("DNI es requerido");

                _generalService.PushNotification_Register(obj);

                return Ok(new { message = "Token registrado exitosamente" });
            }
            catch (Exception e)
            {
                return BadRequest($"Error registrando token: {e.Message}");
            }
        }
    }
}
