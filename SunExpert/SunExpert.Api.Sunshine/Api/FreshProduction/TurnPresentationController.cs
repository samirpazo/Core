using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/turnpresentation")]
    public class TurnPresentationController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;
        public TurnPresentationController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfTurnPresentation_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = _freshProductionService.PrfTurnPresentation_P(dtr);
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
        public IHttpActionResult PrfTurnPresentation_S(PrfTurnPresentation obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfTurnPresentation_S(obj));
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
        public IHttpActionResult PrfTurnPresentation_L(int requestID, int TrnID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfTurnPresentation_L(TrnID));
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
