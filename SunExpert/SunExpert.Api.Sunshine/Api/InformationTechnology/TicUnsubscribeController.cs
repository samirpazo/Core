using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.InformationTechnology
{
    [Authorize]
    [RoutePrefix("api/TicUnsubscribe")]
    public class TicUnsubscribeController : BaseApiController
    {

        private IInformationTechnologyService _informationTechnologyService;
        private IHttpActionResult status;

        public TicUnsubscribeController(IInformationTechnologyService _informationTechnologyService)
        {
            this._informationTechnologyService = _informationTechnologyService;
        }


        #region Paginacion
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TicUnsubscribe_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicUnsubscribe_P(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciañes Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }
                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion


        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult TicUnsubscribe_Save(TicUnsubscribe obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicUnsubscribe_Save(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion

        [HttpPost]
        [Route("list")]
        public async Task<IHttpActionResult> TicUnsubscribe_L(TicUnsubscribe obj, int requestID)
        {
            try
            {
                if (requestID <= 0)
                    return BadRequest("Credenciales Incorrectas");

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                // Si no hay usuario Windows, solo ejecutar el servicio interno
                if (!string.IsNullOrWhiteSpace(obj.UsbWindows))
                {
                    // ⚙️ Leer configuración
                    string baseUrl = ConfigurationManager.AppSettings["ApiBaseUrlTicUnsubscribe"];
                    string apiKey = ConfigurationManager.AppSettings["ApiKeyTicUnsubscribe"];

                    if (string.IsNullOrEmpty(baseUrl) || string.IsNullOrEmpty(apiKey))
                        return BadRequest("Configuración de API externa no encontrada.");

                    // 🧩 Definir endpoint según tipo
                    string endpoint = obj.TypeUnsubscribe == 1 ? "habilitar-usuario" : "deshabilitar-usuario";
                    string fullUrl = $"{baseUrl}{endpoint}";

                    // 🧱 Construir el cuerpo
                    var payload = new
                    {
                        usuario = obj.UsbWindows,
                        ejecutado_por = requestID.ToString()
                    };

                    // 🌐 Llamada HTTP
                    using (var client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Add("x-api-key", apiKey);

                        var response = await client.PostAsJsonAsync(fullUrl, payload);

                        if (!response.IsSuccessStatusCode)
                        {
                            string error = await response.Content.ReadAsStringAsync();
                            return BadRequest($"Error en API externa ({endpoint}): {error}");
                        }
                    }
                }

                // 🧩 Ejecución del proceso interno
                _informationTechnologyService.TicUnsubscribe_L(obj);

                return Ok("Proceso completado correctamente.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
    }
}
