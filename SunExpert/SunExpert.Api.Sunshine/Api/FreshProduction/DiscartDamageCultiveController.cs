using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/discartdamagecultive")]
    public class DiscartDamageCultiveController : BaseApiController
    {

        private IFreshProductionService _freshProductionService;

        public DiscartDamageCultiveController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfDiscartDamageCultive_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = new DataTableAdapter();
                    dta = _freshProductionService.PrfDiscartDamageCultive_P(dtr);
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


        [HttpPost]
        [Route("list")]
        public IHttpActionResult PrfDiscartDamageCultive_L(byte TypeCultive, int RcfID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfDiscartDamageCultiveCE> list = _freshProductionService.PrfDiscartDamageCultive_L(TypeCultive, RcfID);
                    return Ok(list);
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
        [Route("save")]
        public IHttpActionResult PrfDiscartDamageCultive_S(PrfDiscartDamageCultive obj, int requestID)
        {

            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfDiscartDamageCultive_S(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectos");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }


    }
}
