using System;
using System.Web;
using System.Web.Http;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/HarvestScheduleGuide")]
    public class TasHarvestSchedulleGuideController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;
        // GET: TasHarvestSchedule
        public TasHarvestSchedulleGuideController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }

        #region Obtener los datos para guia de remisión de fruta
        [HttpPost]
        [Route("fruitreferralguide")]
        public IHttpActionResult TasHarvestSchedule_fruitReferralGuide(int HvsID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_technicalAssistanceService.TasHarvestSchedule_fruitReferralGuide(HvsID));
                    }
                    else return BadRequest("Credeciales incorrectas");
                }
                else
                    return BadRequest("Credeciales incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Obtener los datos para guia de remisión de material
        [HttpPost]
        [Route("materialreferralguide")]
        public IHttpActionResult TasHarvestSchedule_materialReferralGuide(string HvsID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_technicalAssistanceService.TasHarvestSchedule_materialReferralGuide(HvsID));
                    }
                    else return BadRequest("Credeciales incorrectas");
                }
                else
                    return BadRequest("Credeciales incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        
    }
}
