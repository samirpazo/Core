using System;
using System.Web;
using System.Web.Http;
using SunExpert.Logistics.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/paymentTerms")]
    public class LgsPaymentTermsController : BaseApiController
    {
        private ILogisticsService _logisticsService;

        public LgsPaymentTermsController(ILogisticsService _logisticsService)
        {
            this._logisticsService = _logisticsService;
        }
        [HttpPost]
        [Route("list")]
        public IHttpActionResult LgsPaymentTerms_L(string search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);


                if (usrCurrent == requestID)
                {

                    return Ok(_logisticsService.LgsPaymentTerms_L(search));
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