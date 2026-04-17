using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.ServiceInterface;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnUtilities")]
    public class HmnUtilitiesController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        public HmnUtilitiesController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnUtilities_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _humanresourceService.HmnUtilities_P(dtr);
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
        [Route("ChangeState")]
        public IHttpActionResult HmnUtilities_ChangeState([FromBody] SecUtilitiesRegistrationCE data, int requestID)
        {
            try
            {
                if (data != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        data.SurToken = Guid.NewGuid().ToString("N");
                        var answer = _humanresourceService.HmnUtilities_ChangeState(data);
                        if (answer) 
                        {
                            return Ok(new { success = true, SurToken = data.SurToken });
                        }
                        return BadRequest("Error al cambiar estado");
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Datos Incorrectos");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}