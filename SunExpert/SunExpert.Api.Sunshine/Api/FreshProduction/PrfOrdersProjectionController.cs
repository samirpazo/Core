using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;
using System;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/PrfOrdersProjection")]
    public class PrfOrdersProjectionController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;
        public PrfOrdersProjectionController(IFreshProductionService __freshProductionService)
        {
            this._freshProductionService = __freshProductionService;
        }

        [HttpPost]
        [Route("paginationOrders")]
        public IHttpActionResult PrfOrdersProjection_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshProductionService.PrfOrdersProjection_P(dtr);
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
        [Route("getCertificate")]
        public IHttpActionResult PrfOrdersProjection_getCertificate([FromBody] PrfGetCertificateFilter dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_freshProductionService.PrfOrdersProjection_getCertificate(dtr));
                    }
                    else { return BadRequest("Credenciales Incorrectas"); }
                }
                else { return BadRequest("Credenciales Incorrectas"); }
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfOrdersProjection_I(PrfOrdersProjection dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfOrdersProjection_I(dtr));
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
