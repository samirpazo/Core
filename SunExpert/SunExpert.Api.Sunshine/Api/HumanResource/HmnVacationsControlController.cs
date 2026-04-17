using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnVacationsControl")]
    public class HmnVacationsControlController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        public HmnVacationsControlController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnVacationsControl_P(HmnVacationsControlFilter dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_humanresourceService.HmnVacationsControl_P(dtr));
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
        public IHttpActionResult HmnVacationsControl_S(HmnVacationsControl obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _humanresourceService.HmnVacationsControl_S(obj);
                    return Ok();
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