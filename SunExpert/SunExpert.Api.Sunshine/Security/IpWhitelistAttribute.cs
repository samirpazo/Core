using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace SunExpert.Api.Sunshine.Security
{
    public class IpWhitelistAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            try
            {
                // Leer IPs permitidas desde el Web.config (separadas por comas)
                string allowedIpsConfig = System.Configuration.ConfigurationManager.AppSettings["IpWhitelist"];

                if (string.IsNullOrWhiteSpace(allowedIpsConfig))
                {
                    // Si no hay configuración pero el atributo está presente, denegamos por seguridad
                    actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Acceso denegado: Lista blanca de IPs no configurada en el servidor.");
                    return;
                }

                // Obtener la IP del cliente
                string clientIp = GetClientIp(actionContext.Request);

                // Dividir y limpiar la lista de IPs permitidas
                var allowedIps = allowedIpsConfig.Split(',').Select(ip => ip.Trim()).ToList();

                // Validar si la IP está en la lista (incluyendo localhosts comunes si se desea)
                if (!allowedIps.Contains(clientIp))
                {
                    actionContext.Response = actionContext.Request.CreateErrorResponse(
                        HttpStatusCode.Forbidden, 
                        $"Acceso denegado: La IP {clientIp} no está autorizada para realizar esta operación."
                    );
                    return;
                }
            }
            catch (Exception ex)
            {
                actionContext.Response = actionContext.Request.CreateErrorResponse(
                    HttpStatusCode.InternalServerError, 
                    "Error al validar la lista blanca de IPs: " + ex.Message
                );
                return;
            }

            base.OnActionExecuting(actionContext);
        }

        private string GetClientIp(HttpRequestMessage request)
        {
            // Intentar obtener de HttpContext (Estándar en ASP.NET Web API sobre IIS)
            if (HttpContext.Current != null)
            {
                return HttpContext.Current.Request.UserHostAddress;
            }

            // Verificación si está detrás de un Proxy o Load Balancer
            if (request.Headers.Contains("X-Forwarded-For"))
            {
                return request.Headers.GetValues("X-Forwarded-For").First().Split(',').First().Trim();
            }

            // Fallback para otros escenarios de alojamiento
            if (request.Properties.ContainsKey("MS_HttpContext"))
            {
                dynamic ctx = request.Properties["MS_HttpContext"];
                if (ctx != null)
                {
                    return ctx.Request.UserHostAddress;
                }
            }

            return "Unknown";
        }
    }
}
