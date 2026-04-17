using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.ServiceInterface;
using SunExpert.Security.Domain;
using SunExpert.Security.Service;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/orderpurchase")]
    public class LgsOrderPurchaseController : BaseApiController
    {
        private ILogisticsService _logisticsService;
        ISecurityService _securityService;

        public LgsOrderPurchaseController(ILogisticsService _logisticsService)
        {
            this._logisticsService = _logisticsService;
            _securityService = (ISecurityService)(new SecurityService());
        }

        [HttpPost]
        [Route("byid")]
        public IHttpActionResult LgsOrderPurchase_ByID(LgsOrderPurchaseCE dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {


                        return Ok(_logisticsService.Lgs_OrderPurchase_ByID(dtr));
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
        public IHttpActionResult LgsRequirement_Save(LgsOrderPurchase obj, int requestID, int AccID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    obj.UsrCreateID = usrCurrent;

                    if(obj.OrdDocumentNumber != null)
                    {
                        int ApprovedExit = 0;
                        ApprovedExit = _logisticsService.Lgs_OrderPurchase_VerifyApproved(obj);
                        if (ApprovedExit > 0)
                        {
                            throw new Exception("La orden de compra ha sufrido un cambio en los estados de aprobación, no puede realizar la edición, por favor recargar la pagina");
                        }
                    }
                    

                    List<SecApprovalCircuitCE> list = _logisticsService.LgsOrderPurcharse_Save(ref obj, AccID, requestID);
                    
                    LgsOrderPurchaseCE data = _logisticsService.LgsOrderPurchase_ByOrdID(obj);

                    if(data.SecStatus != null)
                    {
                        // Ejecutar para actualizar detalles y movimientos
                        _logisticsService.LgsOrderPurchase_UpdateDetailsAndMovements(obj.OrdID, obj.TypeOrder, requestID);
                    }

                    if (list.Count > 1)
                    {
                        var result = new LgsRequirementCircuitResponseCE
                        {
                            Order = data,
                            Circuits = list
                        };

                        return Ok(result);
                    }
                    else
                    {
                        List<LgsOrderPurchase> l = new List<LgsOrderPurchase>();
                        l.Add(obj);
                        return Ok(l);

                    }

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
        [Route("setStatus")]
        //  [Authorize]
        public IHttpActionResult setStatus(LgsOrderPurchaseCE obj, int requestID)
        {
            try
            {


                if (obj != null)
                {
                    obj.UsrUpdateID = obj.UsrCreateID;

                    _logisticsService.LgsOrderPurchase_SetStatus(obj);
                    return Ok();
                }
                else
                    return BadRequest("Datos no encontrados");



            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        [HttpPost]
        [Route("pagination")]
        public async Task<IHttpActionResult> pagination(DataTableRequest dr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var result = await _logisticsService.LgsOrderPurchase_P(dr);
                    return Ok(result);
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
        [Route("excel")]
        //  [Authorize]
        public HttpResponseMessage ReportOrder([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (dtr != null && requestID > 0)
                {
                    LgsOrderPurchaseCE obj = dtr.GetFilter<LgsOrderPurchaseCE>();
                    dt = _logisticsService.LgsOrderPurchaseReport(obj);
                    fileName = "Orden De Compra " + obj.OrdDocumentNumber;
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

        [HttpPost]
        [Route("PDF")]
        //  [Authorize]
        public HttpResponseMessage ReportPDF([FromBody] LgsOrderPurchaseCE obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                Stream st = null;
                if (obj != null && requestID > 0)
                {

                    dt = _logisticsService.LgsOrderPurchasePDF(obj);

                    var IsLogistic = _logisticsService.LgsOrderPurchase_VerifyUserLogistic(obj.UsrCreateID.Value);

                    ReportDocument report = new ReportDocument();
                    if (IsLogistic == 0)
                    {
                        report.Load(CrystalDirectoryDev + "SUN_ORDEN_COMPRA.rpt");
                    }
                    else
                    {
                        report.Load(CrystalDirectoryDev + "SUN_ORDEN_COMPRA_OC.rpt");
                    }

                    DataSet ds = new DataSet();

                    dt.TableName = "SUN_ORDEN_COMPRA;1";
                    ds.Tables.Add(dt);
                    report.SetDataSource(ds);
                    st = CrystalHelper.ReportDocumentToStream(report);
                }

                if (st == null)
                {
                    st = new MemoryStream();
                }

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, "application/x-www-form-urlencoded").FileStream)
                };

                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "Orden de Compra"
                };
                resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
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

        #region SAP
        [HttpPost]
        [Route("loadsapoutbound")]
        //  [Authorize]
        public IHttpActionResult loadSAPOutbound(LgsOrderPurchaseCE obj, int UssUserID, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });

                if (obj != null)
                {
                    obj.UsrUpdateID = obj.UsrCreateID;

                    _logisticsService.LoadOrderPurcharseSAP(obj, userSAP, this.ParameterDev.RutaAnexosSAP);
                    return Ok();
                }
                else
                    return BadRequest("Datos no encontrados");



            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("loadsapoutboundDemo")]
        //  [Authorize]
        public async Task<IHttpActionResult> loadSAPOutboundDemo(LgsOrderPurchaseCE obj, int UssUserID, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });

                if (obj != null)
                {
                    obj.UsrUpdateID = obj.UsrCreateID;

                    bool result = await _logisticsService.LoadOrderPurcharseSAPDemo(obj, userSAP, this.ParameterDev.RutaAnexosSAP);
                    return Ok();
                }
                else
                    return BadRequest("Datos no encontrados");



            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("updateAccountDetail")]
        public IHttpActionResult UpdateAccountDetail(LgsOrderPurchaseDetailCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    _logisticsService.LgsOrderPurchaseDetail_UpdateAccount(obj);
                    return Ok();
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion

    }
}