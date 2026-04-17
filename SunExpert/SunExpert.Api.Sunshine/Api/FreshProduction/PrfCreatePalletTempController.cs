using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.FreshProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/PrfCreatePalletTemp")]
    public class PrfCreatePalletTempController : BaseApiController
    {
        private readonly IFreshProductionService _freshProductionService;

        public PrfCreatePalletTempController(IFreshProductionService freshProductionService)
        {
            this._freshProductionService = freshProductionService;
        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult PrfCreatePalletTemp_L(int RequestID, PrfCreatePalletTempFilter obj)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {
                    List<PrfCreatePalletTempCE> dta = _freshProductionService.PrfCreatePalletTemp_L(obj);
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

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfCreatePalletTemp_S(int RequestID, PrfCreatePalletTemp obj)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {
                    obj.UsrCreateID = usrCurrent;
                    PrfCreatePalletTemp dta = _freshProductionService.PrfCreatePalletTemp_S(obj);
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