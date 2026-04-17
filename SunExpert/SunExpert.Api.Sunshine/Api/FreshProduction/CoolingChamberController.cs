using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Web;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{

    [Authorize]
    [RoutePrefix("api/coolingchamber")]
    public class CoolingChamberController : BaseApiController
    {

        private IFreshProductionService _freshProductionService;

        public CoolingChamberController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }





        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfCoolingChamber_S(PrfCoolingChamber coc, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfCoolingChamber_S(coc));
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


        #region Paginación
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfCoolingChamber_P(DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = _freshProductionService.PrfCoolingChamber_P(dtr);
                    return Ok(dta);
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

        [HttpPost]
        [Route("list")]
        public IHttpActionResult PrfCoolingChamber_L([FromBody] PrfCoolingChamberFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfCoolingChamberCE> list = _freshProductionService.PrfCoolingChamber_L(obj);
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

        #region Cooling Chamber - Cargar Informacion de Pallet en Camara
        [HttpPost]
        [Route("getPalletInCamera")]
        public IHttpActionResult PrfCoolingChamberPalletInCamera_S([FromBody] PrfCoolingChamberFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    PrfCoolingChamberCE list = _freshProductionService.PrfCoolingChamberPalletInCamera_S(obj);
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



        #region reporte - distribución de pallets y medida de temperatura en tunel
        [HttpPost]
        [Route("PrfDistributionPalletTemperatureTunnelReport")]
        public HttpResponseMessage PrfDistributionPalletTemperatureTunnelReport(int ChaID, int requestID)
        {
            try
            {
                DataTable dt = null;
                Stream st = null;

                dt = _freshProductionService.PrfDistributionPalletTemperatureTunnelReport(ChaID);

                ReportDocument letter = new ReportDocument();
                letter.Load(this.CrystalDirectoryDev + "PrfDistributionPalletTemperatureTunnelReport.rpt");
                DataSet ds = new DataSet();

                dt.TableName = "PrfPalletTemperatureInTunnel_R;1";
                ds.Tables.Add(dt);
                letter.SetDataSource(ds);


                letter.SetParameterValue("@ChaID", ChaID);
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
        #endregion


        #region reporte - Control de temperatura en camara de producto terminado
        [HttpPost]
        [Route("PrfControlTemperatureChamberProductFinishReport")]
        public HttpResponseMessage PrfControlTemperatureChamberProductFinishReport(int ChaID, int requestID)
        {
            try
            {
                //DataTable dt = new DataTable();



                ReportDocument letter = new ReportDocument();
                letter.Load(CrystalDirectoryDev + "PrfDistributionPalletTemperatureTunnelReport.rpt"); //PrfDistributionPalletTemperatureTunnelReport
                DataSet ds = new DataSet();
                DataTable dt = _freshProductionService.PrfControlTemperatureChamberProductFinishReport(ChaID);
                dt.TableName = "PrfPalletTemperatureInTunnel_R;1"; //ReportTemperaturePalletChamber

                ds.Tables.Add(dt);


                letter.SetDataSource(ds);
                letter.SetParameterValue("@ChaID", ChaID);
                Stream st = CrystalHelper.ReportDocumentToStream(letter);

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, MediaTypeNames.Application.Pdf).FileStream)
                };

                resp.Content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Pdf);

                //var resp = new HttpResponseMessage()
                //{
                //    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, "application/x-www-form-urlencoded").FileStream)
                //};
                //resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                //resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                //{
                //    FileName = "ControlTemperatureChamberProductFinishReport"
                //};
                //resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");


                return resp;


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion


        #region - Reporte de productividad de tunel
        [HttpPost]
        [Route("prfcoolingchamberbatchreport")]
        public IHttpActionResult PrfCoolingChamberBatch_Report(PrfCoolingChamberBatchFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfCoolingChamberBatch_Report(obj));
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



        #region - Reporte convertir datos de productividad de tunel a excel
        [HttpPost]
        [Route("convertexcel")]
        public HttpResponseMessage PrfCoolingChamberBatch_ConvertExcel(List<PrfCoolingChamberBatchExcelCE> obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {
                    dt = CrystalHelper.ConvertToDev(obj);

                    fileName = "Reporte de productividad de tunel";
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
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
        }
        #endregion


        #region - Reporte convertir datos de productividad de tunel a PDF
        [HttpPost]
        [Route("converterpdf")]
        public HttpResponseMessage PrfCoolingChamberBatch_ConverterPdf(PrfCoolingChamberBatchFilter obj, int requestID)
        {
            try
            {
                DataTable dt = CrystalHelper.ConvertToDev(_freshProductionService.PrfCoolingChamberBatch_Report(obj));

                ReportDocument fil = new ReportDocument();
                fil.Load(this.CrystalDirectoryDev + "PrfProductivityTunnelReport.rpt");
                DataSet ds = new DataSet();

                dt.TableName = "PrfCoolingChamberBatch_Report;1";
                ds.Tables.Add(dt);
                fil.SetDataSource(ds);

                fil.SetParameterValue("@DateBegin", obj.DateBegin);
                fil.SetParameterValue("@DateEnd", obj.DateEnd);
                fil.SetParameterValue("@ChaID", obj.ChaID);
                Stream st = CrystalHelper.ReportDocumentToStream(fil);

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, "application/x-www-form-urlencoded").FileStream)
                };

                resp.Content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Pdf);
                //resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                //resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                //{
                //    FileName = "ProductividadTunel"
                //};
                //resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                return resp;

            }
            catch (Exception ex)
            {

                throw ex.GetBaseException();
            }
        }
        #endregion

    }
}