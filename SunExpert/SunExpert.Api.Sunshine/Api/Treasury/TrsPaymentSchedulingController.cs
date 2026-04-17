using System;
using System.Web;
using System.Web.Http;
using Sunexpert.Treasury.Domain.Entity;
using SunExpert.Helper.Plugin;
using SunExpert.Treasury.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Treasury
{
    [Authorize]
    [RoutePrefix("api/TrsPaymentScheduling")]
    public class PrfPaymentSchedulingController : BaseApiController
    {
        private ITreasuryService _treasuryService;
        public PrfPaymentSchedulingController(ITreasuryService treasuryService)
        {
            this._treasuryService = treasuryService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TrsPaymentScheduling_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _treasuryService.TrsPaymentScheduling_P(dtr);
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
        public IHttpActionResult TrsPaymentScheduling_S(TrsPaymentScheduling obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _treasuryService.TrsPaymentScheduling_S(obj);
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

        [HttpPost]
        [Route("list")]
        public IHttpActionResult TrsPaymentScheduling_L(int RequestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {
                    var dta = _treasuryService.TrsPaymentScheduling_L();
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
        [Route("GetItemsPays")]
        public IHttpActionResult TrsPaymentSchedulingPays_List(int PsgId, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _treasuryService.TrsPaymentSchedulingPays_List(PsgId);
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
        [Route("listPays")]
        public IHttpActionResult TrsPaymentScheduling_LP(int RequestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {
                    var dta = _treasuryService.TrsPaymentScheduling_LP();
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

    }
}