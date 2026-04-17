using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.FreshProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction.CreateLayette
{
    [Authorize]
    [RoutePrefix("api/selectPallet")]
    public class ComponentPalletController : BaseApiController
    {
        private IFreshProductionService _freshProducctionService;
        public ComponentPalletController(IFreshProductionService _freshProducctionService)
        {
            this._freshProducctionService = _freshProducctionService;
        }
        [HttpPost]
        [Route("selectPallet")]
        public IHttpActionResult SelectPallet(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfCreateLayetteCE> dta = _freshProducctionService.SelectPallet();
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