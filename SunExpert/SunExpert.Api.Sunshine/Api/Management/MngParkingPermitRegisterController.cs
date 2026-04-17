using System;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Web;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;
using SunExpert.Management.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Management
{
    [RoutePrefix("api/parkingregister")]
    public class MngParkingPermitRegisterController : BaseApiController
    {
        IManagementService _mangementService;
        public MngParkingPermitRegisterController(IManagementService mangementService)
        {
            _mangementService = mangementService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult MngParkingPermitRegister_Save([FromBody] MngParkingPermitRegister reg, int requestID)
        {
            try
            {
                if (reg != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_mangementService.MngParkingPermitRegister_Save(reg));

                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult MngParkingPermitRegister_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _mangementService.MngParkingPermitRegister_P(dtr);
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
                return BadRequest(e.GetBaseException().Message);
            }
        }

        #region PDF
        [HttpPost]
        [Route("showPdf")]
        //  [Authorize]
        public HttpResponseMessage ReportPDF([FromBody] MngParkingPermitRegisterCE obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                Stream st = null;
                if (obj != null && requestID > 0)
                {

                    dt = _mangementService.ReportPDF(obj);
                    //dt = CrystalHelper.ConvertToDev(list);
                    ReportDocument report = new ReportDocument();
                    report.Load(CrystalDirectoryDev + "INGRESO_Y_SALIDA_DE_VEHICULOS.rpt");
                    DataSet ds = new DataSet();
                    dt.TableName = "CRP_MngParkingPermitRegister;1";
                    ds.Tables.Add(dt);
                    report.SetDataSource(ds);
                    //report.SetParameterValue("@Date", obj.Date);
                    st = CrystalHelper.ReportDocumentToStream(report);
                }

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
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                //throw ex.GetBaseException();
                return Request.CreateResponse(HttpStatusCode.BadRequest, "ocurrio un problema.");
                //return new HttpResponseException("");
            }

        }

        #endregion
    }
}
