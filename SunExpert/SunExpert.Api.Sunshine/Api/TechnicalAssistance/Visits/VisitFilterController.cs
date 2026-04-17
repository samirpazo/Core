using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance.Visits
{
    [Authorize]
    [RoutePrefix("api/NOvisitSIRVE")]
    public class VisitFilterController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;

        public VisitFilterController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasVisitPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasVisit_P(dtr);
                        return Ok(dta);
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
        [HttpPost]
        [Route("find")]
        public IHttpActionResult TasVisitFind(int VstID, int requestID)
        {
            try
            {
                if (VstID != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_technicalAssistanceService.TasVisit_S(VstID));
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
    }
}
