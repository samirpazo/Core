using System.Web.Http;
using SunExpert.Api.Sunshine.Security;
using System.Web.Http.Cors;
using SunExpert.Api.Sunshine.App_Start;

namespace SunExpert.Api.Sunshine
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // var cords = new EnableCorsAttribute("*", "*", "*");
            //config.EnableCors(cords);
            // Rutas de API web
            config.MapHttpAttributeRoutes();

            config.MessageHandlers.Add(new TokenValidationHandler());
            //config.Filters.Add(new TokenValidationFilter());
            //config.Filters.Add(new AuthorizeAttribute());

            // Registrar filtro global de excepciones
            config.Filters.Add(new GlobalExceptionFilter());

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

        }
    }
}
