using System;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;
using Hangfire;
using Microsoft.AspNet.SignalR;
using Microsoft.Owin;
using Microsoft.Owin.Cors;
using Owin;
using SunExpert.DinningHall.Service;
using SunExpert.DinningHall.ServiceInterface;
using HangfireGlobalConfig = Hangfire.GlobalConfiguration;
using GlobalConfiguration = System.Web.Http.GlobalConfiguration;
using SunExpert.Api.Sunshine.App_Start.Jobs;
using SunExpert.Api.Sunshine.App_Start.Hangfire;
using System.Configuration;
using SunExpert.Framework.Encrypt;

[assembly: OwinStartup(typeof(SunExpert.Api.Sunshine.App_Start.Startup))]

namespace SunExpert.Api.Sunshine.App_Start
{
    public class Startup : System.Web.HttpApplication
    {
        public void Configuration(IAppBuilder app)
        {
            string server = ConfigurationManager.AppSettings["CONNECTION_SERVER"];
            string db = ConfigurationManager.AppSettings["HANGFIRE_DB"];
            string user = ConfigurationManager.AppSettings["CONNECTION_USER"];
            string password = ConfigurationManager.AppSettings["CONNECTION_PASSWORD"];
            password = Encrypter.Decrypt(password);
            string connection = string.Format("Server={0};Database={1};User Id={2};Password={3};Trusted_Connection=True;integrated security=False;", server, db, user, password);

            // 1. Inicializar Unity antes que Hangfire
            AreaRegistration.RegisterAllAreas();
            UnityConfig.RegisterComponents();

            // Configurar Activator de Unity
            var unityActivator = new UnityJobActivator(UnityConfig.GetContainer());

            HangfireGlobalConfig.Configuration
            .UseSqlServerStorage(@connection)
            .UseActivator(unityActivator);

            // 2. Configuración del dashboard y servidor
            app.UseHangfireDashboard("/hangfire");

            var options = new BackgroundJobServerOptions
            {
                WorkerCount = 6,
                Queues = new[] { "default" },
                Activator = unityActivator // Forzar Activator explícitamente
            };
            app.UseHangfireServer(options);

            // Servidor dedicado: 4 workers para procesar rápido las cajas
            var countingBoxesOptions = new BackgroundJobServerOptions
            {
                WorkerCount = 4,
                Queues = new[] { CountingBoxesPresentationJob.QueueName },
                Activator = unityActivator // Forzar Activator explícitamente
            };
            app.UseHangfireServer(countingBoxesOptions);

            var emailAttachOptions = new BackgroundJobServerOptions
            {
                WorkerCount = 2,
                Queues = new[] { GenEmailWithAttachJob.QueueName },
                Activator = unityActivator
            };
            app.UseHangfireServer(emailAttachOptions);

            var whatsAppOptions = new BackgroundJobServerOptions
            {
                WorkerCount = 5,
                Queues = new[] { WhatsAppTemplateMetaSendJob.QueueName },
                Activator = unityActivator
            };
            app.UseHangfireServer(whatsAppOptions);

            var timeZoneLima = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
            //RecurringJob.AddOrUpdate(
            //    HouseholdAllowanceDailyReportJob.RecurringJobId,
            //    () => HouseholdAllowanceDailyReportJob.ExecuteMonthlyReportJob(),
            //    Cron.Daily(8, 00),
            //    timeZoneLima
            //);

            app.UseCors(CorsOptions.AllowAll);

            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            GlobalConfiguration.Configuration.Formatters.JsonFormatter.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            GlobalConfiguration.Configuration.Formatters.Remove(GlobalConfiguration.Configuration.Formatters.XmlFormatter);


            app.Map("/signalr", map =>
            {
                var ConnectionConfiguration = new HubConfiguration
                {
                    EnableDetailedErrors = true,
                    EnableJSONP = true,
                };
                map.RunSignalR(ConnectionConfiguration);
                map.UseCors(CorsOptions.AllowAll);
            });
            app.MapSignalR();

            IDinningHallService _dinningHallService = (IDinningHallService)(new DinningHallService());
            _dinningHallService.InitializeSqlDependency();
        }
    }
}