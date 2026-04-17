using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction.Turn
{
    [Authorize]
    [RoutePrefix("api/Turnreasonstop")]
    public class TurnReasonStopController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;
        public TurnReasonStopController(IFreshProductionService __freshProductionService)
        {
            this._freshProductionService = __freshProductionService;
        }


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfTurnReasonStopPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _freshProductionService.PrfTurnReasonStop_P(dtr);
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
        [HttpPost]
        [Route("list")]
        public IHttpActionResult PrfTurnReasonStopList(int TypeArea, byte TypeShip, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {


                    return Ok(_freshProductionService.PrfTurnReasonStop_L(TypeArea, TypeShip));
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
        public IHttpActionResult PrfTurn_Save(PrfTurnReasonStop obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _freshProductionService.PrfTurnReasonStop_Save(obj);
                    return Ok();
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
