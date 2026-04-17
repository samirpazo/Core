using SunExpert.Helper.Plugin;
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
    [RoutePrefix("api/taskUsers")]
    public class TltTaskUsersController : BaseApiController
    {
        private IUtilityService _utilityService;
        public TltTaskUsersController(IUtilityService utilityService)
        {
            this._utilityService = utilityService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TltTaskUsers_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _utilityService.TltTaskUsers_P(obj);
                        return Ok(model);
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
        [Route("save")]
        public IHttpActionResult TltTaskUsers_S(TltTaskUsers obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_utilityService.TltTaskUsers_S(obj));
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
    }
}