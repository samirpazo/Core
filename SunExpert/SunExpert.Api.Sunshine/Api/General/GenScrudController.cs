using System;
using System.Web;
using System.Web.Http;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.Domain.Filter;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api/GenScrud")]
    public class GenScrudController : BaseApiController
    {
        IGeneralService _generalService;
        private IHttpActionResult status;
        public GenScrudController(IGeneralService generalService)
        {
            _generalService = generalService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult GenScrud_Save(GenScrud obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _generalService.GenScrud_Save(obj);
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
        public IHttpActionResult GenScrud_L(GenScrudFilter obj, int requestID)
        {

            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_generalService.GenScrud_L(obj));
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
