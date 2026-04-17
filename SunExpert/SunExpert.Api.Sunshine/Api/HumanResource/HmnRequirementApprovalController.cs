using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Newtonsoft.Json;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnRequirementApproval")]
    public class HmnRequirementApprovalController : BaseApiController
    {
        IHumanResourceService _service;

        public HmnRequirementApprovalController(IHumanResourceService service)
        {
            _service = service;
        }

        #region Save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnRequirementApproval_Save([FromBody] HmnRequirementApproval obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj = _service.HmnRequirementApproval_Save(obj);
                        return Ok(obj);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Pagination
        [HttpPost]
        [Route("paginate")]
        public IHttpActionResult HmnRequirementApproval_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                     int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                     if (usrCurrent == requestID)
                     {
                        var result = _service.HmnRequirementApproval_P(dtr);
                        return Ok(result);
                     }
                     return BadRequest("Credenciales Incorrectas");
                }
                return BadRequest("Datos nulos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region List
        [HttpPost]
        [Route("list")]
        public IHttpActionResult HmnRequirementApproval_L(int requestID)
        {
            try
            {
                 int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                 if (usrCurrent == requestID)
                 {
                    var result = _service.HmnRequirementApproval_L();
                    return Ok(result);
                 }
                 return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region ByReqID
        [HttpPost]
        [Route("byReqID")]
        public IHttpActionResult HmnRequirementApproval_ByReqID(int reqID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var result = _service.HmnRequirementApproval_ByReqID(reqID);
                        return Ok(result);
                    }
                    return BadRequest("Credenciales Incorrectas");
                }
                return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region SaveBatch
        [HttpPost]
        [Route("saveBatch")]
        public IHttpActionResult HmnRequirementApproval_SaveBatch([FromBody] List<HmnRequirementApproval> list, int reqID, int requestID)
        {
            try
            {
                if (list != null && list.Count > 0 && requestID > 0 && reqID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        string approvalsJson = JsonConvert.SerializeObject(list);
                        _service.HmnRequirementApproval_SaveBatch(reqID, approvalsJson, usrCurrent);
                        return Ok();
                    }
                    return BadRequest("Credenciales Incorrectas");
                }
                return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region GetCircuit
        [HttpPost]
        [Route("getCircuit")]
        public IHttpActionResult HmnRequirementApproval_GetCircuit(int reqID, int reqPstID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var result = _service.HmnRequirementApproval_GetCircuit(reqID, reqPstID);
                        return Ok(result);
                    }
                    return BadRequest("Credenciales Incorrectas");
                }
                return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Approve
        [HttpPost]
        [Route("approve")]
        public IHttpActionResult HmnRequirementApproval_Approve([FromBody] HmnRequirementApproval obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        obj.UsrCreateID = usrCurrent;
                        _service.HmnRequirementApproval_Approve(obj);
                        return Ok();
                    }
                    return BadRequest("Credenciales Incorrectas");
                }
                return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion
    }
}
