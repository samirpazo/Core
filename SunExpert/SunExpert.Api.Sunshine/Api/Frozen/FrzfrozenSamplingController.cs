using System;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Web;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/frozenSampling")]
    public class FrzfrozenSamplingController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzfrozenSamplingController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzfrozenSampling_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _frozenProductionService.FrzfrozenSampling_P(dtr);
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
        [Route("save")]
        public IHttpActionResult FrzfrozenSampling_Save([FromBody] FrzfrozenSampling obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzfrozenSampling_Save(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }


        }

        [HttpPost]
        [Route("samplingRPdf")]
        public HttpResponseMessage PrfReport_sampling_RPdf([FromBody] FrzfrozenSamplingCE obj, int requestID)
        {
            try
            {
                Stream st = null;
                DataTable dt = _frozenProductionService.PrfReport_sampling_RPdf(obj);

                ReportDocument report = new ReportDocument();

                if (obj.TypeCultive == 3)
                {
                    report.Load(CrystalDirectoryDev + "FrzSamplingReceptionPalta_Report.rpt");
                    dt.TableName = "FrzSamplingReceptionPalta_Report;1";
                }

                if (obj.TypeCultive == 1)
                {
                    report.Load(CrystalDirectoryDev + "FrzSamplingReceptionMangoes_Report.rpt");
                    dt.TableName = "FrzSamplingReceptionMangoes_Report;1";
                }

                DataSet ds = new DataSet();


                ds.Tables.Add(dt);

                report.SetDataSource(ds);

                st = CrystalHelper.ReportDocumentToStream(report);

                if (st == null)
                {
                    st = new MemoryStream();
                }

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, MediaTypeNames.Application.Pdf).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Pdf);
                return resp;

                //ReportDocument letter = new ReportDocument();
                //DataSet ds = new DataSet();
                //if (obj.TypeCultive == 3)
                //{
                //    letter.Load(CrystalDirectoryDev + "FrzReportDamagePalta.rpt"); // archivo cristal

                //    dt.TableName = "FrzSamplingReceptionPalta_Report;1"; // nombre del dataset
                //}
                //else
                //{
                //    letter.Load(this.CrystalDirectoryDev + "FrzReportDamageMangoes.rpt"); // archivo cristal
                //    dt.TableName = "FrzSamplingReceptionMangoes_Report;1"; // nombre del query
                //}




                //ds.Tables.Add(dt);
                //letter.SetDataSource(ds);

                //letter.SetParameterValue("@DateBegin", obj.DateBegin);
                //letter.SetParameterValue("@TypeCultive", obj.TypeCultive);
                ////letter.SetParameterValue("@DateEnd", obj.DateEnd);

                ////letter.SetParameterValue("@RcfID", obj.RcfID);
                //Stream st = CrystalHelper.ReportDocumentToStream(letter);

                //var resp = new HttpResponseMessage()
                //{
                //    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, "application/x-www-form-urlencoded").FileStream)
                //};
                //resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                //resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                //{
                //    FileName = "Reporte muestreo Recepcion Congelado"
                //};
                //resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                //return resp;


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        [HttpPost]
        [Route("searchDetailS")]
        public IHttpActionResult FrzfrozenSampling_S(FrzfrozenSamplingCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzfrozenSampling_S(obj));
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
        [Route("send")]
        public IHttpActionResult FrzfrozenSampling_Delete([FromBody] FrzfrozenSampling obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzfrozenSampling_Delete(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }


        }

        [HttpPost]
        [Route("searchsamplingllpid")]
        public IHttpActionResult samplingSearch_LlpID(FrzfrozenSamplingCE obj, int requestID)

        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.samplingSearch_LlpID(obj));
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
    }
}