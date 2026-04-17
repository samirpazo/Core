using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.FreshProduction.Service.Functions;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/hydrothermaltreatmentreport")]
    public class HydrothermalTreatmentReportController : BaseApiController
    {

        private IFreshProductionService _freshProductionService;

        public HydrothermalTreatmentReportController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }


        #region reporte de tratamiendo hidrotermico
        [HttpPost]
        [Route("list")]
        public IHttpActionResult PrfHydrothermalTreatmentReport_R(PrfHydrothermalTreatmentReportFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfHydrothermalTreatmentReportCE> list = _freshProductionService.PrfHydrothermalTreatmentReport_R(obj);
                    return Ok(list);
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
        #endregion


        #region Generar excel de reporte de PrePacking
        [HttpPost]
        [Route("PrfHydrothermalTreatmentReportDownload")]
        public HttpResponseMessage PrfHydrothermalTreatmentReportDownload_R(List<PrfHydrothermalTreatmentReportCE> obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {
                    dt = ConvertToDataTable.ToDataTable(obj);

                    fileName = "Reporte de ingreso de materia prima ";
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
        #endregion


        #region reporte - tratamiento hidrotermico
        [HttpPost]
        [Route("prfHydrothermalTreatmentReportPdf")]
        public HttpResponseMessage prfHydrothermalTreatmentReportPdf_R(PrfHydrothermalTreatmentReportFilter obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                Stream st = null;

                dt = _freshProductionService.PrfHydrothermalTreatmentReportPdf_R(obj);

                ReportDocument letter = new ReportDocument();
                letter.Load(this.CrystalDirectoryDev + "PrfHydrothermalTreatmentReport.rpt");
                DataSet ds = new DataSet();

                dt.TableName = "PrfHydrothermalTreatmentReport;1";
                ds.Tables.Add(dt);
                letter.SetDataSource(ds);


                st = CrystalHelper.ReportDocumentToStream(letter);

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, "application/x-www-form-urlencoded").FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "HydrothermalTreatment"
                };
                resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                return resp;


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion

    }
}