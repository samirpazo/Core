using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain.Customize;
using SunExpert.Security.Domain.Entity;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Security
{

    [Authorize]
    [RoutePrefix("api/SecDesktopNotification")]
    public class SecDesktopNotificationController : BaseApiController
    {
        private readonly ISecurityService _securityService;

        public SecDesktopNotificationController(ISecurityService securityService)
        {
            _securityService = securityService;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("list")]
        public IHttpActionResult SecDesktopNotification_L(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    var dta = _securityService.SecDesktopNotificationCE_L(new SecDesktopNotificationCE());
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
        [Route("save")]
        public IHttpActionResult List(SecDesktopNotification usr, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _securityService.SecDesktopNotificationInsert(usr);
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


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfAlbaran_P([FromBody] DataTableRequest dtr,
                                                                            int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _securityService.SecDesktopNotificationByPagination(dtr);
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
