using System;
using System.Web;
using System.Web.Http;
using SunExpert.Api.Sunshine.Api;
using SunExpert.General.Domain.Entity;
using SunExpert.General.Domain.Filter;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

[Authorize]
[RoutePrefix("api/genprofession")]
public class GenProfessionController : BaseApiController
{
    IGeneralService _generalService;
    public GenProfessionController(IGeneralService generalService)
    {
        _generalService = generalService;
    }
    [HttpPost]
    [Route("pagination")]
    public IHttpActionResult GenProfession_P([FromBody] DataTableRequest dtr, int requestID)
    {
        try
        {
            int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

            if (usrCurrent == requestID)
            {

                return Ok(_generalService.GenProfession_P(dtr));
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
    public IHttpActionResult Save([FromBody] GenProfession obj, int requestID)
    {
        try
        {
            if (obj != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    _generalService.GenProfession_Save(obj);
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
            return BadRequest(e.Message);
        }
    }

    [HttpPost]
    [Route("list")]
    public IHttpActionResult GenProfessionList(GenProfessionFilter obj, int requestID)
    {
        try
        {
            if (obj != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var model = _generalService.GenProfessionList(obj);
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