using System;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction.Report
{
    [Authorize]
    [RoutePrefix("api/reportReceptionFresh")]
    public class ReceptionFreshRController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;
        public ReceptionFreshRController(IFreshProductionService __freshProductionService)
        {
            this._freshProductionService = __freshProductionService;
        }

        [HttpPost]
        [Route("qualityMaterial")]
        public HttpResponseMessage PrfReportReceptionFresh_QualityMaterial_R(PrfTurnCE obj)
        {
            try
            {
                DataTable dt = null;
                dt = this._freshProductionService.PrfReportReceptionFresh_QualityMaterial_R(obj);
                string fileName = "INSPECCION SOBRE LA CALIDAD DE LA MATERIA PRIMA";
                string filter = "Fecha:" + obj.TnrDateBegin.ToString("yyyy-MM-dd");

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
        [Route("brixR")]
        public HttpResponseMessage PrfReport_BRIX_R(PrfTurnCE obj)
        {
            try
            {
                DataTable dt = dt = this._freshProductionService.PrfReport_BRIX_R(obj);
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
        [Route("entryMaterial")]
        //  [Authorize]
        public HttpResponseMessage PrfReport_EntryMaterial(PrfTurnCE obj)
        {
            try
            {
                DataTable dt = null;
                dt = this._freshProductionService.PrfReport_EntryMaterial(obj);
                string fileName = "REPORTE DE INGRESO DE MATERIA PRIMA - RECEPCION FRESCOS";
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
        [Route("brixRPdf")]
        public HttpResponseMessage PrfReport_BRIX_RPdf([FromBody] PrfTurnCE obj, int requestID)
        {
            try
            {

                DataTable dt = _freshProductionService.PrfReport_BRIX_R(obj);

                ReportDocument letter = new ReportDocument();
                if (obj.TypeCultive == 3)
                {
                    letter.Load(this.CrystalDirectoryDev + "reporte_de_brix_palta.rpt"); // archivo cristal

                    dt.TableName = "PrfReport_BRIX_P;1"; // nombre del dataset
                }
                else
                {
                    letter.Load(this.CrystalDirectoryDev + "reporte_de_brix.rpt"); // archivo cristal
                    dt.TableName = "PrfReport_BRIX;1"; // nombre del dataset
                }

                DataSet ds = new DataSet();


                ds.Tables.Add(dt);
                letter.SetDataSource(ds);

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

        [HttpPost]
        [Route("IntakeRPdf")]
        public HttpResponseMessage PrfReport_INTAKE_RPdf([FromBody] PrfTurnCE obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                Stream st = null;

                dt = _freshProductionService.PrfReportReceptionFresh_QualityMaterial_R(obj);

                ReportDocument letter = new ReportDocument();

                if (obj.TypeCultive == 1)
                {
                    letter.Load(this.CrystalDirectoryDev + "reporte_de_intake.rpt"); // archivo cristal
                    dt.TableName = "PrfReportReceptionFresh_QualityMaterial;1"; // nombre del procedimiento
                }

                else
                {
                    letter.Load(this.CrystalDirectoryDev + "reporte_de_intake.rpt"); // archivo cristal
                    dt.TableName = "PrfReportReceptionFresh_QualityMaterial;1"; // nombre del dataset

                }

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
