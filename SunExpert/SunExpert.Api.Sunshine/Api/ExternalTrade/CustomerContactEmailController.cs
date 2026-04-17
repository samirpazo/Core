using System;
using System.Web;
using System.Web.Http;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.ExternalTrade
{
    [Authorize]
    [RoutePrefix("api/extcustomercontactemail")]
    public class CustomerContactEmailController : BaseApiController
    {
        private IExternalTradeService _externalTradeService;

        public CustomerContactEmailController(IExternalTradeService _externalTradeService)
        {
            this._externalTradeService = _externalTradeService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult ExtCustomerContactEmail_S([FromBody] ExtCustomerContactEmail obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtCustomerContactEmail_S(obj));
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
        public IHttpActionResult ExtCustomerContactEmail_L(int requestID, int CctID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtCustomerContactEmail_L(CctID));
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