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
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/commitmentcarriermaterial")]
    public class TasCommitmentCarrierMaterialController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;

        public TasCommitmentCarrierMaterialController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasCommitmentCarrierMaterialController_Save(TasCommitmentCarrierMaterial obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasCommitmentCarrierMaterial_Save(obj));
                    //return Ok();
                }
                else
                {
                    return BadRequest("Credenciales Incorrectos");
                }
            }
            catch (Exception e)
            {

                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasCommitmentCarrierMaterialPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasCommitmentCarrierMaterial_P(dtr);

                        return Ok(dta);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("downloadtemplate")]
        public HttpResponseMessage DownloadTemplate(TasCommitmentCarrierMaterialCE obj, int requestID)
        {

            try
            {
                DataTable dt = null;
                Stream st = null;

                dt = _technicalAssistanceService.TasCommitmentLetterPDF(obj);

                //string pathPDF = @"PrfConnectSQLite:\Users\cculupu\Documents\compro\";
                ReportDocument letter = new ReportDocument();
                letter.Load(this.CrystalDirectoryDev + "CommitmentCarrierMaterial.rpt");
                DataSet ds = new DataSet();

                dt.TableName = "CommitmentLetter";
                ds.Tables.Add(dt);
                letter.SetDataSource(ds);

                //letter.SetParameterValue("@CcmID", obj.CcmID);
                //letter.ExportToDisk(ExportFormatType.PortableDocFormat, pathPDF + "Pruebas.pdf");

                st = CrystalHelper.ReportDocumentToStream(letter);

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, "application/x-www-form-urlencoded").FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "Compromiso"
                };
                resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                return resp;

                //letter.ExportToDisk(ExportFormatType.PortableDocFormat, pathPDF + "Pruebas.pdf");

                //return letter;
            }
            catch (Exception e)
            {

                throw e;
            }


        }

    }
}