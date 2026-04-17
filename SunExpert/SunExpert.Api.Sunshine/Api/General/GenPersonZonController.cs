using System;
using System.Web;
using System.Web.Http;
using SunExpert.General.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.General
{
    [RoutePrefix("api/general/personzon")]
    public class GenPersonZonController : BaseApiController
    {
        IGeneralService _generalService;
        public GenPersonZonController(IGeneralService generalService)
        {
            _generalService = generalService;
        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult GenPersonZon_List(string Search, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _generalService.GenPersonZon_List(Search);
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
        [Route("SubZonlist")]
        public IHttpActionResult GenPersonSubZon_List(int PszZonID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _generalService.GenPersonSubZon_List(PszZonID);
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