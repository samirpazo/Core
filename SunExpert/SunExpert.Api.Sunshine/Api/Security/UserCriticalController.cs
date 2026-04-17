using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain.Entity;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Security
{

    [Authorize]
    [RoutePrefix("api/userCritical")]
    public class UserCriticalController : BaseApiController
    {
        private readonly ISecurityService _securityService;

        public UserCriticalController(ISecurityService securityService)
        {
            _securityService = securityService;
        }


        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnAgreementCritical_I(HmnAgreementCriticality crt, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _securityService.HmnAgreementCritical_I(crt);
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
        public IHttpActionResult HmnAgreementCritical_P([FromBody] DataTableRequest dtr,
                                                                            int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _securityService.HmnAgreementCritical_P(dtr);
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
