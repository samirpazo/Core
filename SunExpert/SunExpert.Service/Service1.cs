using System;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Diagnostics;
using System.Net.Http;
using System.ServiceProcess;
using SunExpert.General.Domain;
using SunExpert.General.Service;
using SunExpert.Security.Service;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace SunExpert.Service
{
    public partial class Service1 : ServiceBase
    {
        EventLog oEventLog;
        public Service1()
        {
            InitializeComponent();

            oEventLog = new EventLog();

            if (!EventLog.SourceExists("TipoCambioSAPsa"))
            {
                EventLog.CreateEventSource("TipoCambioSAPsa", "Application");
            }

            oEventLog.Source = "TipoCambioSAPsa";
            oEventLog.Log = "Application";
        }

        protected override void OnStart(string[] args)
        {
            timer3.Start();
        }

        protected override void OnStop()
        {
            timer3.Stop();
        }

        private async void timer3_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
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
                    oEventLog.WriteEntry("PAGINA: " + html);
                    System.Diagnostics.Debug.WriteLine($"Tipo de cambio actualizado correctamente: FECHA={date}");
                }
                else
                {
                    dynamic json = await _securityService.GetExchangeRate();

                    //Convercion a Decimal
                    decimal rateUSD = Convert.ToDecimal(json.rateUSD);
                    decimal rateEUR = Convert.ToDecimal(json.rateEUR);
                    decimal rateLIB = Convert.ToDecimal(json.rateLIB);
                    decimal rateMXN = Convert.ToDecimal(json.rateMXN);

                    _securityService.SecExchangeRateSaveSAP(date, rateUSD, rateEUR, rateLIB, rateMXN);

                    oEventLog.WriteEntry("FECHA: " + date.ToLongDateString());
                }                   
            }
            catch (Exception ex)
            {
                oEventLog.WriteEntry("ERROR: " + ex.Message);
            }
        }
    }
}
