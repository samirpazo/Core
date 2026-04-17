using System;
using System.Web;
using System.Web.Http;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance.Visits
{

    public class TechnicalVisitBySupervisorByDateController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;

        public TechnicalVisitBySupervisorByDateController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        [HttpPost]
        [Authorize]
        [Route("api/technicalVisit/bySupervisorByDate")]
        public IHttpActionResult ListBySupervisorByDate([FromBody] TasTechnicalVisitCE dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_technicalAssistanceService.TasTechnicalVisitByNtpIDByDate(dtr));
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
