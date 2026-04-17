using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.ServiceInterface;
using SunExpert.Security.Domain;

namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/requirementpermit")]
    public class LgsRequirementPermitController : BaseApiController
    {
        private ILogisticsService _logisticsService;

        public LgsRequirementPermitController(ILogisticsService _logisticsService)
        {
            this._logisticsService = _logisticsService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult Pagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _logisticsService.LgsRequirementPermit_P(dtr);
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
        public IHttpActionResult save([FromBody] LgsRequirementPermit dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        _logisticsService.LgsRequirementPermit_Save(dtr);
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
        [Route("user")]
        public IHttpActionResult users(LgsRequirementPermitCE obj, int requestID)
        {
            try
            {
                if (requestID > 0 || obj == null)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {


                        return Ok(_logisticsService.LgsRequirementPermit_ListUser(obj));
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
        [Route("byuser")]
        public IHttpActionResult byuser(LgsRequirementPermitCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {


                        return Ok(_logisticsService.LgsRequirementPermit_ByUser(obj));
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
        [Route("copyallPermit")]
        public IHttpActionResult CopyallPermit([FromBody] List<SecUserCE> usrs, int usrID, int requestID)
        {
            try
            {
                if (usrID > 0 && usrs != null && usrs.Count > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    //int usrCurrent = requestID;
                    if (usrCurrent == requestID)
                    {
                        _logisticsService.CopyallPermit(usrID, usrs, requestID);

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
                return BadRequest(e.GetBaseException().Message);
            }
        }
    }
}
