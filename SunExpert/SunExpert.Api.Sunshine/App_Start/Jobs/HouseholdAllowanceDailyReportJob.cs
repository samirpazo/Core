using Hangfire;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Data;
using Unity;

namespace SunExpert.Api.Sunshine.App_Start.Jobs
{
    public class HouseholdAllowanceDailyReportJob
    {
        public const string RecurringJobId = "household-allowance-report-18years-daily";

        private readonly IHumanResourceService _humanResourceService;

        public HouseholdAllowanceDailyReportJob(IHumanResourceService humanResourceService)
        {
            _humanResourceService = humanResourceService;
        }

        [AutomaticRetry(Attempts = 3)]
        public void ProcessMonthlyReport()
        {
            var now = DateTime.Now;

            DataTable dt = _humanResourceService.HmnHouseHoldAllowanceReport_Only18Years();

           //si mi datatable trae al menos una fila, entonces se ejecuta el proceso de generaci�n del reporte
            if (dt.Rows.Count > 0)
            {
                var title = "Hijos proximos a cumplir 18 años";
                var filter = "Fecha de ejecución: " + now.ToString("dd/MM/yyyy");

                var pck = ExportHelper.DataTableToExcelGeneral(dt, title, filter);
                var stream = ExportHelper.ExcelToStream(pck);
                var bytes = stream.ToArray();

                var email = new GenEmailCE
                {
                    emailTo = "vhuaman@sunshineperu.com,msseminario@sunshineperu.com,lcampos@sunshineperu.com",
                    subject = "[SE] Alerta asignacion familiar - 18 años",
                    bodyMail = "Alerta de trabajadores con hijos - 18 años cumplidos. el dia de " + now.ToString("dd/MM/yyyy"),
                    attachments = new List<AttachmentFileCE>
                {
                    new AttachmentFileCE
                    {
                        nameFile = "Reporte_Asignacion_Familiar_" + now.ToString("yyyyMM") + ".xlsx",
                        attachmentBytes = bytes
                    }
                }
                };

                GenEmailWithAttachJob.Enqueue(email);
            }
        }

        public static void ExecuteMonthlyReportJob()
        {
            var container = UnityConfig.GetContainer();
            var job = (HouseholdAllowanceDailyReportJob)container.Resolve(typeof(HouseholdAllowanceDailyReportJob));
            job.ProcessMonthlyReport();
        }
    }
}
