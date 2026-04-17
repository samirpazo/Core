using Hangfire;
using Microsoft.AspNet.SignalR.Client;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Logger;
using System;
using System.Configuration;

namespace SunExpert.Api.Sunshine.App_Start.Jobs
{
    public class CountingBoxesPresentationJob
    {
        public const string QueueName = "counting-boxes";

        private readonly IFreshProductionService _freshProductionService;

        public CountingBoxesPresentationJob(IFreshProductionService freshProductionService)
        {
            _freshProductionService = freshProductionService;
        }

        public void ProcessSingleBox(PrfCountingBoxesPresentation box, int requestID, string identifier)
        {
            try
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Procesando caja: {box.CbpCode} - ID: {identifier} - Usr: {requestID}");

                _freshProductionService.PrfCountingBoxesPresentation_S(box, requestID);

                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] ✅ Caja procesada exitosamente: {box.CbpCode}");

                NotifyCountingUpdate();
            }
            catch (Exception ex)
            {
                // Importante: en Jobs de Hangfire NO siempre existe HttpContext, y LogHelper puede fallar.
                // No tocamos el Logger global; solo prevenimos que este job se caiga por el logger.
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] ❌ Error procesando caja {box?.CbpCode}: {ex}");

                try
                {
                    LogHelper.Log(LogTarget.File, ex);
                }
                catch (Exception logEx)
                {
                    // Fallback: evitar que el job falle por el propio logger
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] ⚠️ Error escribiendo log (sin HttpContext): {logEx}");
                }

                throw; // mantener retry de Hangfire
            }
        }

        public static string EnqueueSingleBox(PrfCountingBoxesPresentation box, int requestID)
        {
            string identifier = $"{box.CbpCode ?? "BOX"}-{DateTime.Now:HHmmss}";

            // Encolar en una cola dedicada, para poder asignarle workers específicos
            return BackgroundJob.Enqueue<CountingBoxesPresentationJob>(
                QueueName,
                job => job.ProcessSingleBox(box, requestID, identifier)
            );
        }

        private void NotifyCountingUpdate()
        {
            try
            {
                var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                var hub = connection.CreateHubProxy("notification");
                connection.Start().Wait();
                hub.Invoke("SendMessageTagCountPacking", "updateCountPacking");
                connection.Stop();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error notificando SignalR: {ex.Message}");
            }
        }
    }
}
