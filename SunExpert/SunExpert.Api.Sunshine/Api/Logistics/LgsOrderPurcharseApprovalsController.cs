using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.ServiceInterface;


namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/orderpurchaseApprovals")]
    public class LgsOrderPurcharseApprovalsController : BaseApiController
    {
        private ILogisticsService _logisticsService;

        public LgsOrderPurcharseApprovalsController(ILogisticsService _logisticsService)
        {
            this._logisticsService = _logisticsService;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult pagination(DataTableRequest dr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    return Ok(_logisticsService.LgsOrderPurchase_ApprovalList(dr));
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
