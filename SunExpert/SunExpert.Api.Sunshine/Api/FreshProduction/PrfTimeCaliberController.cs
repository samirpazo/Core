using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/PrfTimeCaliber")]
    public class PrfTimeCaliberController : BaseApiController
    {
        private readonly IFreshProductionService _freshproductionService;

        public PrfTimeCaliberController(IFreshProductionService freshproductionService)
        {
            _freshproductionService = freshproductionService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfTimeCaliber_Save(PrfTimeCaliber dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_freshproductionService.PrfTimeCaliber_Save(dtr));
                    }
                    else { return BadRequest("Credenciales Incorrectas"); }
                }
                else { return BadRequest("Error dtr NUll"); }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult SlsBoarginSchedule_P(DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshproductionService.PrfTimeCaliber_P(dtr);
                        return Ok(dta);
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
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