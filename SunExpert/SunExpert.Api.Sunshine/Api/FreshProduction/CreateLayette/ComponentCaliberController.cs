using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.FreshProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction.CreateLayette
{
    [Authorize]
    [RoutePrefix("api/listCaliber")]
    public class ComponentCaliberController : BaseApiController
    {
        private IFreshProductionService _freshProducctionService;
        public ComponentCaliberController(IFreshProductionService _freshProductionService)
        {
            this._freshProducctionService = _freshProductionService;
        }
        [HttpPost]
        [Route("listCaliber")]
        public IHttpActionResult listCaliber(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfCreateLayetteCE> dta = _freshProducctionService.listCaliber();
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
