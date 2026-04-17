using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/alerthistory")]
    public class AlertHistoryController : BaseApiController
    {

        private IFreshProductionService _freshProductionService;

        public AlertHistoryController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfAlertHistory_S(PrfAlertHistory alh, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfAlertHistory_S(alh));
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
        [Route("suppliesnotrecommended")]
        public IHttpActionResult TasAlertHistory_SuppliesNotRecommended(int FltID, DateTime date, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasListSuppliesCE> dta = _freshProductionService.TasAlertHistory_SuppliesNotRecommended(FltID, date);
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

    }
}