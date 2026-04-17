using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain.Customize;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Security
{
    [Authorize]
    public class SecAlertController : BaseApiController
    {
        private ISecurityService _securityService;
        public SecAlertController(ISecurityService securityService)
        {
            _securityService = securityService;
        }
        [HttpPost]
        [Route("api/transaction/byalert")]
        // GET: api/User
        public IHttpActionResult byalert(SecAlertCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID) return Ok(_securityService.SecTransaction_ByAlert(obj));
                    else return BadRequest("Credenciales Incorrectas");
                }
                else return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("api/alert/alertPagination")]
        // GET: api/User
        public IHttpActionResult alertP(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID) return Ok(_securityService.SecAlert_P(obj));
                    else return BadRequest("Credenciales Incorrectas");
                }
                else return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("api/alert/check")]
        // GET: api/User
        public IHttpActionResult alertcheck(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    _securityService.SecAlert_Check(); return Ok();
                }
                else return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }



    }
}
