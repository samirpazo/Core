using System;
using System.Web;
using System.Web.Http;
using SunExpert.Logistics.ServiceInterface;


namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/LgsOrderTraceability")]
    public class LgsOrderTraceabilityController : BaseApiController
    {
        private ILogisticsService _logisticsService;

        public LgsOrderTraceabilityController(ILogisticsService _logisticsService)
        {
            this._logisticsService = _logisticsService;
        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult LgsOrderTraceability_List(string ArtCode, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _logisticsService.LgsOrderTraceability_List(ArtCode);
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
