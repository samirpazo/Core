using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.ExternalTrade
{
    [Authorize]
    [RoutePrefix("api/liquidation")]
    public class LiquidationController : BaseApiController
    {

        private IExternalTradeService _externalTradeService;

        public LiquidationController(IExternalTradeService _externalTradeService)
        {
            this._externalTradeService = _externalTradeService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult ExtLiquidation_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = _externalTradeService.ExtLiquidation_P(dtr);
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
        [Route("getDetail")]
        public IHttpActionResult ExtLiquidationDetail_search(int requestID, int ExlID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<ExtLiquidationDetailCE> dta = _externalTradeService.ExtLiquidationDetail_search(ExlID);
                    return Ok(dta);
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
        public IHttpActionResult ExtLiquidation_Save([FromBody] ExtLiquidation obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtLiquidation_Save(obj));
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