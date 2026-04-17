using System;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;


namespace SunExpert.Api.Sunshine.Api.Frozen.ReportMaduracion
{
    [Authorize]
    [RoutePrefix("api/reportmaduration")]
    public class ReportMadurationController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public ReportMadurationController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("kardexMadurationExcel")]
        public HttpResponseMessage FrzReportKardexMaduration_Excel(FrzReportKardexMadurationCE obj)
        {
            try
            {
                DataTable dt = dt = this._frozenProductionService.FrzReportKardexMaduration(obj);
                string fileName = "KARDEX DE MADURACIÓN";
                string filter = "";

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(dt, fileName, filter).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                return resp;
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
        }

        [HttpPost]
        [Route("kardexMadurationPDF")]
        public HttpResponseMessage FrzReportKardexMaduration_PDF(FrzReportKardexMadurationCE obj)
        {
            try
            {
                DataTable dt = _frozenProductionService.FrzReportKardexMaduration(obj);
                ReportDocument letter = new ReportDocument();
                letter.Load(this.CrystalDirectoryDev + "Report_kardex_maduration.rpt");
                DataSet ds = new DataSet();

                dt.TableName = "FrzReportKardexMaduration;1";
                ds.Tables.Add(dt);

                letter.SetParameterValue("@DateBegin", obj.DateBegin);
                letter.SetParameterValue("@DateEnd", obj.DateEnd);
                Stream st = CrystalHelper.ReportDocumentToStream(letter);


                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, "application/x-www-form-urlencoded").FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "KardexMaduración"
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