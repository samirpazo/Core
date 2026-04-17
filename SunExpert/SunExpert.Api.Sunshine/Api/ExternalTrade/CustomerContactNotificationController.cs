using System;
using System.Web;
using System.Web.Http;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.ExternalTrade
{
    [Authorize]
    [RoutePrefix("api/extcustomercontactnotification")]
    public class CustomerContactNotificationController : BaseApiController
    {
        private IExternalTradeService _externalTradeService;

        public CustomerContactNotificationController(IExternalTradeService _externalTradeService)
        {
            this._externalTradeService = _externalTradeService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult ExtCustomerContactNotification_S([FromBody] ExtCustomerContactNotification obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtCustomerContactNotification_S(obj));
                    //return Ok();
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }


        [HttpPost]
        [Route("list")]
        public IHttpActionResult ExtCustomerContactNotification_L(int requestID, int CctID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtCustomerContactNotification_L(CctID));
                    //return Ok();
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

    }
}