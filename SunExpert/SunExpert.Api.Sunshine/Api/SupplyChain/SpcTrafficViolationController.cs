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
    [RoutePrefix("api/SpcTrafficViolation")]
    public class SpcTrafficViolationController : BaseApiController
    {
        private ISupplyChainService _supplyChainService;

        public SpcTrafficViolationController(ISupplyChainService supplyChainService)
        {
            _supplyChainService = supplyChainService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult SpcTrafficViolation_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _supplyChainService.SpcTrafficViolation_P(dtr);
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
        public IHttpActionResult SpcTrafficViolation_S([FromBody] SpcTrafficViolation obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _supplyChainService.SpcTrafficViolation_S(obj);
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
        [Route("trafficviolationcarrierslist")]
        public IHttpActionResult SpcTrafficViolationCarrier_L(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var dta = _supplyChainService.SpcTrafficViolationCarrier_L();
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
        [Route("trafficviolationvehicleslist")]
        public IHttpActionResult SpcTrafficViolationCarrier_L(SpcTrafficViolationFilter flt, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var dta = _supplyChainService.SpcTrafficViolationVehicle_L(flt);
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