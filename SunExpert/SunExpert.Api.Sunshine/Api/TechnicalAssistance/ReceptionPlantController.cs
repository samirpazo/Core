using System;
using System.Web;
using System.Web.Http;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/ReceptionPlant")]
    public class ReceptionPlantController : BaseApiController
    {
        private readonly ITechnicalAssistanceService _technicalAssistanceService;

        public ReceptionPlantController(ITechnicalAssistanceService technicalAssistanceService)
        {
            _technicalAssistanceService = technicalAssistanceService;
        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult TasReceptionPlantList([FromBody] TasReceptionFreshCE dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        var dta = _technicalAssistanceService.PrfReceptionPlant_L(dtr);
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
        [Route("listD")]
        public IHttpActionResult TasReceptionPlantList_Data(string RegSerie, string RegNumber, int RequestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {
                    var dta = _technicalAssistanceService.TasReceptionPlantList_Data(RegSerie, RegNumber);
                    return Ok(dta);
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