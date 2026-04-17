using System;
using System.Web;
using System.Web.Http;
using SunExpert.Api.Sunshine.Api;
using SunExpert.General.Domain.Entity;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

[Authorize]
[RoutePrefix("api/GenPositionTrainings")]
public class GenPositionTrainingsController : BaseApiController
{
    IGeneralService _generalService;
    public GenPositionTrainingsController(IGeneralService generalService)
    {
        _generalService = generalService;
    }
    [HttpPost]
    [Route("pagination")]
    public IHttpActionResult GenPositionTrainings_P([FromBody] DataTableRequest dt, int requestID)
    {
        try
        {
            int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

            if (usrCurrent == requestID)
            {
                return Ok(_generalService.GenPositionTrainings_P(dt));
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
    public IHttpActionResult GenPositionTrainings_S(GenPositionTrainings obj, int requestID)
    {
        try
        {
            int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
            if (usrCurrent == requestID)
            {
                _generalService.GenPositionTrainings_S(obj);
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