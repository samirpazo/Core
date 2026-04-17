using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using SunExpert.General.Domain;
using SunExpert.General.Service;
using SunExpert.Security.Service;
using SunExpert.Security.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using Unity;

namespace SunExpert.Api.Sunshine.App_Start.Jobs
{
	public class ChangeTypeJob
	{
		public async Task Execute()
        {
            try
            {
                
                var now = DateTime.Now;
                var start = new TimeSpan(23, 55, 0);
                var end = new TimeSpan(0, 35, 0);

                // Si el rango cruza medianoche, se maneja correctamente
                bool isInRange = (now.TimeOfDay >= start) || (now.TimeOfDay <= end);

                if (!isInRange)
                {
                    //Console.WriteLine($"Fuera del horario permitido, no se ejecuta el job.");
                    System.Diagnostics.Debug.WriteLine($"🕐 Fuera del horario permitido, no se ejecuta el job.");
                    return;
                }

                GenParameterCE prm = new GenParameterCE();
                GeneralService _generalService = new GeneralService();
                SecurityService _securityService = new SecurityService();

                prm = _generalService.GenParameter_Search(new GenParameterFilter { PrmName = "ExchangeRateAPI" });                              
               
                var date = DateTime.Now;

                if (int.Parse(prm.PrmValue) == 1)
                {
                    string html = "";
                    using (HttpClient client = new HttpClient())
                    {
                        HttpResponseMessage response = await client.GetAsync("https://www.sbs.gob.pe/app/pp/SISTIP_PORTAL/Paginas/Publicacion/TipoCambioPromedio.aspx");
                        html = await response.Content.ReadAsStringAsync();

                    }
                    _securityService.SecExchangeRateUpdateSAP(date, html);
                    System.Diagnostics.Debug.WriteLine($"Tipo de cambio actualizado correctamente: FECHA={date}");
                }
                else {
                    dynamic json = await _securityService.GetExchangeRate();

                    if (json == null)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error: respuesta vacía de GetExchangeRate().");
                        return;
                    }

                    // Convercion a Decimal
                    decimal rateUSD = Convert.ToDecimal(json.rateUSD);
                    decimal rateEUR = Convert.ToDecimal(json.rateEUR);
                    decimal rateLIB = Convert.ToDecimal(json.rateLIB);
                    decimal rateMXN = Convert.ToDecimal(json.rateMXN);

                    _securityService.SecExchangeRateSaveSAP(date, rateUSD, rateEUR, rateLIB, rateMXN);

                    System.Diagnostics.Debug.WriteLine($"🕐Tipo de cambio actualizado correctamente: USD=[{rateUSD}]");
                 }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al ejecutar el trabajo: {ex.Message}");
            }
        }

        public static async Task Main()
        {
            try
            {
                var container = UnityConfig.GetContainer();

                var job = container.Resolve<ChangeTypeJob>();

                await  job.Execute();
            }
            catch (Exception ex)
            {
                Trace.TraceError($"Error en ExecuteBirthdayJob: {ex}");
            }
        }
    }
}