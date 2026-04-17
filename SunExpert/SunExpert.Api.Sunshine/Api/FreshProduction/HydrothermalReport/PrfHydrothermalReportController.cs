using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using Sunexpert.FreshProduction.Domain;
using SunExpert.FreshProduction.Service.Functions;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;


namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/HydrothermalReport")]
    public class PrfHydrothermalReportController : BaseApiController
    {
        private IFreshProductionService _freshProducctionService;
        public PrfHydrothermalReportController(IFreshProductionService _freshProductionService)
        {
            this._freshProducctionService = _freshProductionService;
        }


        [HttpPost]
        [Route("PrfHydrothermalReportExcel")]
        public HttpResponseMessage PrfHydrothermalReportDownload_Excel(List<HydrothermalReportCE> obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {
                    dt = ConvertToDataTable.ToDataTable(obj);

                    fileName = "Reporte de hidrotermico";
                    filter = "";
                }
                else
                {
                    dt = new DataTable();
                }

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(dt, fileName, filter).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                return resp;
            }
            catch (Exception e)
            {
                throw e.GetBaseException();
            }
        }


        [HttpPost]
        [Route("PrfHydrothermalReportPDF")]
        public HttpResponseMessage PrfHydrothermalReportDownload_PDF([FromBody] HydrothermalReportCE obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                Stream st = null;

                dt = _freshProducctionService.PrfHydrothermalReport_List(obj);

                ReportDocument letter = new ReportDocument();
                letter.Load(this.CrystalDirectoryDev + "reporte_hidrotermico_turno.rpt"); // archivo cristal


                dt.TableName = "PrfReporteHydrothermal;1"; // nombre del procedimiento almacenado
                DataSet ds = new DataSet();

                ds.Tables.Add(dt);
                letter.SetDataSource(ds);

                letter.SetParameterValue("@DateBegin", obj.DateBegin);
                letter.SetParameterValue("@DateEnd", obj.DateEnd);

                st = CrystalHelper.ReportDocumentToStream(letter);

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, "application/x-www-form-urlencoded").FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "LetterTemperature"
                };
                resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                return resp;


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

    }
}