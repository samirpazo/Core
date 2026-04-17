using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Customize;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.Utility
{
    [Authorize]
    [RoutePrefix("api/TltTaskCondition")]
    public class TltTaskConditionController : BaseApiController
    {

        private IUtilityService _utilityService;
        public TltTaskConditionController(IUtilityService utilityService)
        {
            this._utilityService = utilityService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TltTaskCondition_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _utilityService.TltTaskCondition_P(obj);
                        return Ok(model);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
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
        [Route("save")]
        public IHttpActionResult TltTaskCondition_Save(TltTaskCondition obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_utilityService.TltTaskCondition_Save(obj));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult TltTaskCondition_L(TltTaskConditionCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _utilityService.TltTaskCondition_L(obj);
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
    }
}