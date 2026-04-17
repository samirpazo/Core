using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using Newtonsoft.Json;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.ServiceInterface;
using SunExpert.Security.Domain;
using SunExpert.Security.Service;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/requirement")]
    public class LgsRequirementController : BaseApiController
    {
        private ILogisticsService _logisticsService;
        ISecurityService _securityService;
        public LgsRequirementController(ILogisticsService _logisticsService)
        {
            _securityService = (ISecurityService)(new SecurityService());
            this._logisticsService = _logisticsService;
        }

        #region Obtener los bienes y servicios
        [HttpPost]
        [Route("goodservicelist")]
        public IHttpActionResult LgsGoodService_List(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_logisticsService.LgsGoodService_List());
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
        #endregion

        #region Validar cuando el pedido que hace debe ser de la cantidad que ha solicitado
        [HttpPost]
        [Route("validatequantitybypurchase")]
        public IHttpActionResult LgsRequirement_ValidateQuantityByPurchase(LgsRequirementCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_logisticsService.LgsRequirement_ValidateQuantityByPurchase(obj));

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
        #endregion

        #region Traer todos los requerimiento que ya llegaron a almacen y que aún no han sido atendidos
        [HttpPost]
        [Route("requirementpurchasebyuser")]
        public IHttpActionResult LgsRequirement_RequirementPurchaseByUser(LgsRequirementBlockCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_logisticsService.LgsRequirement_RequirementPurchaseByUser(obj));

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
        #endregion


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult LgsRequirement_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _logisticsService.LgsRequirement_P(dtr);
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
        [Route("paginationH")]
        public IHttpActionResult LgsRequirement_PH([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _logisticsService.LgsRequirement_PH(dtr);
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
        [Route("saveT")]
        public IHttpActionResult LgsRequirement_SaveTransaction(LgsRequirement obj, int requestID, int AccID)
        {
            try
            {

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {


                    return Ok(_logisticsService.LgsRequirement_Save(obj, AccID));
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
        public IHttpActionResult LgsRequirement_Save(LgsRequirement obj, int requestID)
        {
            try
            {


                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {


                    return Ok(_logisticsService.LgsRequirement_Save(obj, 0));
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
        [Route("detailpagination")]
        public IHttpActionResult LgsRequirementDetail_Pagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _logisticsService.LgsRequirementDetail_Pagination(dtr);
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
        [Route("byid")]
        public IHttpActionResult Lgs_Requirement_ByID(LgsRequirementCE dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {


                        return Ok(_logisticsService.Lgs_Requirement_ByID(dtr));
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
        [Route("detailByRequirement")]
        public IHttpActionResult detailByRequirement(LgsRequirementCE dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_logisticsService.LgsRequirementDetail_ByReq(dtr));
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

        #region accountconceptservice
        [HttpPost]
        [Route("account")]
        public IHttpActionResult LgsAccountConcept_L(string ConName, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID) return Ok(_logisticsService.LgsAccountConcept_L(ConName));
                else return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("concept")]
        public IHttpActionResult LgsServiceConcept_L(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID) return Ok(_logisticsService.LgsServiceConcept_L());
                else return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion

        #region SAP
        [HttpPost]
        [Route("loadsapoutbound")]
        ////  [Authorize]
        public IHttpActionResult loadSAPOutbound(LgsRequirementCE obj, int UssUserCode)
        {
            try
            {
                LgsRequirementCE obtemp = new LgsRequirementCE();
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserCode });
                //  obtemp = _logisticsService.Lgs_Requirement_ByID(obj);


                _logisticsService.loadSAP(obj, userSAP);
                return Ok();
                /*   if (obtemp != null)
                   {
                       obtemp.UsrUpdateID = obj.UsrCreateID;
                       obtemp.RequestDispatchedSAP = obj.RequestDispatchedSAP;
                       obtemp.RequestRegisteredSAP = obj.RequestRegisteredSAP;
                       obtemp.RequestCollectedSAP = obj.RequestCollectedSAP;
                       obtemp.RequestComments = obj.RequestComments;
                       obtemp.RequestAccount = obj.RequestAccount;
                       obtemp.NtpCollectedID = obj.NtpCollectedID;
                       obtemp.NtpDispatchedID = obj.NtpDispatchedID;


            }
                else
                    return BadRequest("Datos no encontrados");*/



            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("loadsapoutbound_api")]
        public async Task<IHttpActionResult> loadsapoutbound_api(LgsRequirementCE obj, int UssUserCode)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserCode });
                bool result = await _logisticsService.loadsapoutbound_api(obj, userSAP);
                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        //Generacion de Documento
        [HttpPost]
        [Route("reportpdf")]
        public HttpResponseMessage PrintReportRequeriment(LgsRequirementCE obj, int requestID)
        {
            try
            {
                Stream st = null;
                if (obj != null)
                {

                    ReportDocument report = new ReportDocument();
                    report = OutRequeriment((int)obj.ReqID);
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
        private ReportDocument OutRequeriment(int ReqID)
        {
            try
            {
                LgsRequirementCE obj = new LgsRequirementCE();
                obj.ReqID = ReqID;
                obj = _logisticsService.Lgs_Requirement_ByID(obj);

                ReportDocument report = new ReportDocument();
                report.Load(CrystalDirectoryDev + "rptOutRequeriment.rpt");
                DataSet ds = new DataSet();

                List<LgsRequirementCE> requeriment = new List<LgsRequirementCE>();
                requeriment.Add(obj);

                DataTable dtAdmonition = CrystalHelper.ConvertToDev<LgsRequirementCE>(requeriment);
                dtAdmonition.TableName = "LgsRequeriment";
                ds.Tables.Add(dtAdmonition);
                //
                DataTable dtReport = CrystalHelper.ConvertToDev(obj.Detail);
                dtReport.TableName = "LgsRequerimentDetail";
                ds.Tables.Add(dtReport);

                report.SetDataSource(ds);
                return report;
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPost]
        [Route("excel")]
        //  [Authorize]
        public HttpResponseMessage ReportReceive([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (dtr != null && requestID > 0)
                {
                    LgsRequirementCE obj = dtr.GetFilter<LgsRequirementCE>();
                    dt = _logisticsService.LgsRequirementDetail_R(obj);
                    fileName = "Listado de Requerimientos";
                    filter = "Lista de requerimientos en fecha:" + obj.BeginDate.ToString() + " - " + obj.EndDate.ToString();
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
        [Route("pdf")]
        public HttpResponseMessage RequerimentPrinter(LgsRequirementCE obj, int requestID)
        {
            try
            {
                Stream st = null;
                if (obj != null)
                {
                    ReportDocument report = new ReportDocument();
                    report = Requeriment((int)obj.ReqID);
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
        private ReportDocument Requeriment(int ReqID)
        {
            try
            {
                LgsRequirementCE obj = new LgsRequirementCE();
                obj.ReqID = ReqID;
                obj = _logisticsService.Lgs_Requirement_ByID(obj);

                ReportDocument report = new ReportDocument();
                report.Load(CrystalDirectoryDev + "rptOrderPurchase.rpt");
                DataSet ds = new DataSet();

                List<LgsRequirementCE> requeriment = new List<LgsRequirementCE>();
                requeriment.Add(obj);

                DataTable dtAdmonition = CrystalHelper.ConvertToDev<LgsRequirementCE>(requeriment);
                dtAdmonition.TableName = "LgsRequeriment";
                ds.Tables.Add(dtAdmonition);
                //
                DataTable dtReport = CrystalHelper.ConvertToDev(obj.Detail);
                dtReport.TableName = "LgsRequerimentDetail";
                ds.Tables.Add(dtReport);

                report.SetDataSource(ds);
                return report;
            }
            catch (Exception)
            {
                throw;
            }
        }
        //DataTable LgsRequirementDetail_R(LgsRequirementCE obj)
        #endregion

        [HttpPost]
        [Route("reportexcel")]
        //  [Authorize]
        public HttpResponseMessage ReportReceive(byte typerequirement, int area, string init, string end, byte status, int cmp)
        {
            try
            {
                LgsRequirementCE obj = new LgsRequirementCE();
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (typerequirement > 0 && status > 0)
                {
                    obj.TypeRequirement = (byte)typerequirement;
                    obj.BeginDate = DateTime.Parse(init);
                    obj.EndDate = DateTime.Parse(end);
                    obj.AreID = (int)area;
                    obj.TypeRequirement = (byte)typerequirement;
                    obj.ReqStatus = (byte)status;
                    obj.CmpID = (int)cmp;
                    dt = _logisticsService.LgsRequirementCEReportReceive(obj);
                    fileName = "Requerimientos";
                    filter = "Lista de requerimientos en fecha:" + init + " - " + end;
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
        [Route("SealCodeByDerID")]
        public IHttpActionResult Lgs_Requirement_SealCodeByDerID(LgsRequirementDetailCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        int? DerID = obj.DerID;
                        return Ok(_logisticsService.Lgs_Requirement_SealCodeByDerID(DerID));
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
