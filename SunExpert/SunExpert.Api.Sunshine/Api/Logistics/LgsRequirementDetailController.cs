using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.ServiceInterface;
using SunExpert.Security.Service;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/requirementdetail")]
    public class LgsRequirementDetailController : BaseApiController
    {
        private ILogisticsService _logisticsService;
        ISecurityService _securityService;
        public LgsRequirementDetailController(ILogisticsService _logisticsService)
        {
            _securityService = (ISecurityService)(new SecurityService());
            this._logisticsService = _logisticsService;
        }

        #region guardar liberacion
        [HttpPost]
        [Route("savereleased")]
        public IHttpActionResult LgsRequirementDetailReleased_Save(LgsRequirementDetailReleased obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        _logisticsService.LgsRequirementDetailReleased_Save(obj);
                        return Ok();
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
        [Route("excelAutorizeDetail")]
        //  [Authorize]
        public HttpResponseMessage ReportExcelAtorize([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (dtr != null && requestID > 0)
                {
                    LgsRequirementDetailCE obj = dtr.GetFilter<LgsRequirementDetailCE>();
                    dt = _logisticsService.LgsRequirementAuthorizeReport(obj);
                    fileName = "Listado de Requerimientos por Atender";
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
        [Route("paginationdetail")]
        public IHttpActionResult LgsRequirementDetail_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _logisticsService.LgsRequirementDetail_Authorize(dtr);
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
        public IHttpActionResult LgsRequirementDetail_Save([FromBody] List<LgsRequirementDetail> dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        _logisticsService.LgsRequirementDetail_Save(dtr);
                        return Ok();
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

    }
}
