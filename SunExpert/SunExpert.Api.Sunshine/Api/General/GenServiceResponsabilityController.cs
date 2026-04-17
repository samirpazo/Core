using System;
using System.Web;
using System.Web.Http;
using SunExpert.Api.Sunshine.Api;
using SunExpert.General.Domain.Entity;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

[Authorize]
[RoutePrefix("api/GenServiceResponsability")]
public class GenServiceResponsabilityController : BaseApiController
{
    IGeneralService _generalService;
    public GenServiceResponsabilityController(IGeneralService generalService)
    {
        _generalService = generalService;
    }
    [HttpPost]
    [Route("pagination")]
    public IHttpActionResult GenServiceResponsability_P([FromBody] DataTableRequest dt, int requestID)
    {
        try
        {
            int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

            if (usrCurrent == requestID)
            {
                return Ok(_generalService.GenServiceResponsability_P(dt));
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
    public IHttpActionResult GenServiceResponsability_S(GenServiceResponsability obj, int requestID)
    {
        try
        {
            int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
            if (usrCurrent == requestID)
            {
                _generalService.GenServiceResponsability_S(obj);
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

    [HttpPost]
    [Route("list")]
    public IHttpActionResult GenServiceResponsability_L(int requestID)
    {
        try
        {
            if (requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _generalService.GenServiceResponsability_L();
                    return Ok(model);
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