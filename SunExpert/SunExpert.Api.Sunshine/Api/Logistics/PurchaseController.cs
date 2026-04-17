using System;
using System.Web;
using System.Web.Http;
using SunExpert.Logistics.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/purchase")]
    public class PurchaseController : BaseApiController
    {
        private ILogisticsService _logisticsService;

        public PurchaseController(ILogisticsService _logisticsService)
        {
            this._logisticsService = _logisticsService;
        }

        [HttpPost]
        [Route("TypePurchase")]
        public IHttpActionResult LgsTypePurchase_L(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {


                        return Ok(_logisticsService.LgsTypePurchase_L());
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
        [Route("PurchasingManager")]
        public IHttpActionResult LgsPurchasingManager_L(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_logisticsService.LgsPurchasingManager_L());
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
        [Route("OperationClassPurchase")]
        public IHttpActionResult LgsOperationClassPurchase_L(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {


                        return Ok(_logisticsService.LgsOperationClassPurchase_L());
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
