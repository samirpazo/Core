using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Filters;
using System.Diagnostics;

namespace SunExpert.Api.Sunshine.App_Start
{
    public class GlobalExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext context)
        {
            try
            {
                var ex = context.Exception.GetBaseException();
                // Reemplazar Trace por el logger del proyecto (SunExpert.Logger) si existe
                Trace.TraceError($"Unhandled exception: {ex.Message}\n{ex.StackTrace}");
            }
            catch
            {
                // no interrumpir por fallos en el logging
            }

            // Obtener configuración de forma segura (puede ser nula en algunos escenarios)
            var config = context.ActionContext?.ControllerContext?.Configuration ?? GlobalConfiguration.Configuration;

            var response = context.Request.CreateResponse(
                HttpStatusCode.InternalServerError,
                new
                {
                    message = "Error interno del servidor.",
                    // mostrar detalle sólo si la política de la configuración lo permite
                    detail = config.IncludeErrorDetailPolicy == IncludeErrorDetailPolicy.Always
                              ? context.Exception.Message
                              : "Contacte al administrador."
                });

            context.Response = response;
        }
    }
}