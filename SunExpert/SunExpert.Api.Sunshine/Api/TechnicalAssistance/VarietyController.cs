using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;
//

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/variety")]
    public class VarietyController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;

        public VarietyController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasVarietyPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _technicalAssistanceService.TasVariety_P(dtr);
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
        [Route("save")]
        public IHttpActionResult TasVariety_Save(TasVariety obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasVariety_Save(obj));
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