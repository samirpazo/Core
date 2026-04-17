using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/requirementApproval")]
    public class LgsRequirementApprovalController : BaseApiController
    {
        private ILogisticsService _logisticsService;
        public LgsRequirementApprovalController(ILogisticsService _logisticsService)
        {
            this._logisticsService = _logisticsService;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult LgsRequirement_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _logisticsService.LgsRequirement_Pending_P(dtr);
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
