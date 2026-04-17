using System;
using System.Web;
using System.Web.Http;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/rework")]
    public class PrfReworkController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;

        public PrfReworkController(IFreshProductionService __freshProductionService)
        {
            this._freshProductionService = __freshProductionService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfLotDiscartRework_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);


                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _freshProductionService.PrfLotDiscartRework_P(dtr);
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

    }
}