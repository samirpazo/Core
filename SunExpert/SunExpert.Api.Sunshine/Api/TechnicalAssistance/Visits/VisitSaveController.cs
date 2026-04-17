using System;
using System.Web;
using System.Web.Http;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance.Visits
{
    public class VisitSaveController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;

        public VisitSaveController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        [HttpPost]
        [Authorize]
        [Route("api/NOvisitSIRVE/save")]
        public IHttpActionResult save([FromBody] TasVisit dtr, int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _technicalAssistanceService.TasVisit_save(dtr);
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
    }
}
