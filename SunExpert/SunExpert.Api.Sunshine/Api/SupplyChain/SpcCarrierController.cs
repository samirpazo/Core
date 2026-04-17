using SunExpert.Helper.Plugin;
using SunExpert.SupplyChain.Domain.Entity;
using SunExpert.SupplyChain.Domain.Filter;
using SunExpert.SupplyChain.ServiceInterface;
using System;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.SupplyChain
{

    [Authorize]
    [RoutePrefix("api/SpcCarrier")]
    public class SpcCarrierController : BaseApiController
    {
        private ISupplyChainService _supplyChainService;

        public SpcCarrierController(ISupplyChainService supplyChainService)
        {
            _supplyChainService = supplyChainService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult SpcCarrier_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _supplyChainService.SpcCarrier_P(dtr);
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
        public IHttpActionResult SpcCarrier_L(SpcCarrierFilter obj, int RequestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {
                    var dta = _supplyChainService.SpcCarrier_L(obj);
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
        public IHttpActionResult SpcCarrier_S(SpcCarrier obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _supplyChainService.SpcCarrier_S(obj);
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