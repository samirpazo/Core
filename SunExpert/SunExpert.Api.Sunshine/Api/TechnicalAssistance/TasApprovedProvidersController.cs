using System;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/approvedproviders")]
    public class TasApprovedProvidersController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;

        public TasApprovedProvidersController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasApprovedProviders_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasApprovedProviders_P(dtr);

                        return Ok(dta);
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("excel")]
        public HttpResponseMessage reportApprovedProviders_excel(TasApprovedProvidersCE obj)
        {
            try
            {
                DataTable dt = dt = this._technicalAssistanceService.TasApprovedProviders_Report(obj);
                string fileName = "CONTROL DE INDICE DE MADUREZ DE LA FRUTA";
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
        [Route("pdf")]
        public HttpResponseMessage reportApprovedProviders_pdf([FromBody] TasApprovedProvidersCE obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                Stream st = null;
                dt = _technicalAssistanceService.TasApprovedProviders_Report(obj);

                ReportDocument letter = new ReportDocument();
                letter.Load(this.CrystalDirectoryDev + "TasApprovedProvidersReport.rpt"); // archivo cristal
                DataSet ds = new DataSet();

                dt.TableName = "TasApprovedProviders_Report;1"; // nombre del sp
                ds.Tables.Add(dt);
                letter.SetDataSource(ds);

                letter.SetParameterValue("@TypeCultive", obj.TypeCultive);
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