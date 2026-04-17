using System;
using System.Web;
using System.Web.Http;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.ExternalTrade
{
    [Authorize]
    [RoutePrefix("api/liquidationExpense")]
    public class LiquidationExpenseController : BaseApiController
    {

        private IExternalTradeService _externalTradeService;

        public LiquidationExpenseController(IExternalTradeService _externalTradeService)
        {
            this._externalTradeService = _externalTradeService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult ExtLiquidationExpense_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = _externalTradeService.ExtLiquidationExpense_P(dtr);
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
        public IHttpActionResult ExtLiquidationExpense_Save([FromBody] ExtLiquidationExpense obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtLiquidationExpense_Save(obj));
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