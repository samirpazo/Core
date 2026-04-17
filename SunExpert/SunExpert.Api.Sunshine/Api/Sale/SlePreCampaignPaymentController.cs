using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Sale
{
    [Authorize]
    [RoutePrefix("api/precampaignpayment")]
    public class SlePreCampaignPaymentController : BaseApiController
    {
        private ISaleService _saleService;

        public SlePreCampaignPaymentController(ISaleService _saleService)
        {
            this._saleService = _saleService;
        }


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult SlePreCampaignPayment_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _saleService.SlePreCampaignPayment_P(dtr);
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
        [Route("save")]
        public IHttpActionResult SlePreCampaignPayment_S(SlePreCampaignPayment obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_saleService.SlePreCampaignPayment_S(obj));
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