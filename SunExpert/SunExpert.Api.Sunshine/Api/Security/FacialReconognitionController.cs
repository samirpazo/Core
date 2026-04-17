using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.Security.Domain.Entity;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Security
{

    [Authorize]
    [RoutePrefix("api/FacialReconognition")]
    public class FacialReconognitionController : BaseApiController
    {
        private readonly ISecurityService _securityService;
        private IHttpActionResult status;

        public FacialReconognitionController(ISecurityService securityService)
        {
            _securityService = securityService;
        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult FacialReconognition_L(int areID, int requestID)
        {

            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_securityService.FacialReconognition_L(areID));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
    }
}
