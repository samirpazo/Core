using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.ExternalTrade
{
    [Authorize]
    [RoutePrefix("api/shipment")]
    public class ShipmentController : BaseApiController
    {
        private IExternalTradeService _externalTradeService;

        public ShipmentController(IExternalTradeService _externalTradeService)
        {
            this._externalTradeService = _externalTradeService;
        }

        [HttpPost]
        [Route("getSaleOrder")]
        public IHttpActionResult ExtShipment_Search(int requestID, string DocNum)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<ExtShipmentCE> dta = _externalTradeService.ExtShipment_Search(DocNum);
                    return Ok(dta);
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
        [Route("getNotifier")]
        public IHttpActionResult ExtShipmentNotifier_S(int requestID, string EspID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<ExtShipmentNotifierCE> dta = _externalTradeService.ExtShipmentNotifier_S(EspID);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }


        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult ExtShipment_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = _externalTradeService.ExtShipment_P(dtr);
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


        [HttpPost]
        [Route("save")]
        public IHttpActionResult ExtShipment_Save([FromBody] ExtShipment obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtShipment_Save(obj));
                    //return Ok();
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

        [HttpPost]
        [Route("downloadInstruction")]
        public HttpResponseMessage ExtShipment_InstructionDownload(ExtShipmentCE obj, int requestID)
        {

            try
            {
                DataTable dt = null;
                Stream st = null;

                dt = _externalTradeService.ExtShipment_InstructionDownload(obj);

                //string pathPDF = @"PrfConnectSQLite:\Users\cculupu\Documents\compro\";
                ReportDocument letter = new ReportDocument();
                letter.Load(this.CrystalDirectoryDev + "ExtBoardingInstruction.rpt");
                DataSet ds = new DataSet();

                dt.TableName = "ShippingInstruction";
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
                    FileName = "ShippingInstruction"
                };
                resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                return resp;
            }
            catch (Exception e)
            {

                throw e;
            }


        }

        [HttpPost]
        [Route("donwloadLetterTemperature")]
        public HttpResponseMessage donwloadLetterTemperature(ExtShipmentCE obj, int requestID)
        {

            try
            {
                DataTable dt = null;
                Stream st = null;

                dt = _externalTradeService.ExtShipment_LetterTemperature(obj);

                //string pathPDF = @"PrfConnectSQLite:\Users\cculupu\Documents\compro\";
                ReportDocument letter = new ReportDocument();
                letter.Load(this.CrystalDirectoryDev + "ExtLetterTemperature.rpt");
                DataSet ds = new DataSet();

                //dt.TableName = "LetterTemperature";
                //ds.Tables.Add(dt);
                //letter.SetDataSource(ds);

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
                    FileName = "LetterTemperature"
                };
                resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                return resp;
            }
            catch (Exception e)
            {

                throw e;
            }


        }



    }
}