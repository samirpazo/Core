using System;
using System.Web;
using System.Web.Http;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.ExternalTrade
{
    [Authorize]
    [RoutePrefix("api/ship")]
    public class TransportController : BaseApiController
    {
        private IExternalTradeService _externalTradeService;

        public TransportController(IExternalTradeService _externalTradeService)
        {
            this._externalTradeService = _externalTradeService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult ExtTransport_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = _externalTradeService.ExtTransport_P(dtr);
                    return Ok(dta);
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
        [Route("save")]
        public IHttpActionResult ExtTransport_S(ExtTransport shp, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtTransport_S(shp));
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