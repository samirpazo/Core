using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnRemoteWork")]
    public class HmnRemoteWorkController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        public HmnRemoteWorkController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnRemoteWork_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _humanresourceService.HmnRemoteWork_P(dtr);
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
        public IHttpActionResult HmnRemoteWork_S(HmnRemoteWork obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_humanresourceService.HmnRemoteWork_S(obj));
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

        #region Listar
        [HttpPost]
        [Route("list")]
        public IHttpActionResult HmnRemoteWork_L()
        {
            try
            {
                var dta = _humanresourceService.HmnRemoteWork_L();
                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion
    }
}