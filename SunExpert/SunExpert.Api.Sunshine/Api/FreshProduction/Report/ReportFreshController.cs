using System;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction.Report
{
    [Authorize]
    [RoutePrefix("api/reportFresh")]
    public class ReportFreshController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;


        public ReportFreshController(IFreshProductionService freshProductionService)
        {
            _freshProductionService = freshProductionService;
        }

        [HttpPost]
        [Route("massbalance")]
        public HttpResponseMessage PRFMassBalance_Report(ReportFreshFilter obj)
        {
            try
            {

                DataTable dt = _freshProductionService.PRFMassBalance_Report(obj);

                ReportDocument letter = new ReportDocument();

                letter.Load(this.CrystalDirectoryDev + "reporte_de_brix.rpt"); // archivo cristal
                dt.TableName = "PrfReport_BRIX;1"; // nombre del dataset


                DataSet ds = new DataSet();


                ds.Tables.Add(dt);
                letter.SetDataSource(ds);

                //letter.SetParameterValue("@DateBegin", obj.DateBegin);
                //letter.SetParameterValue("@DateEnd", obj.DateEnd);
                Stream st = CrystalHelper.ReportDocumentToStream(letter);

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, "application/x-www-form-urlencoded").FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "BRIX"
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