using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction.SampleDamage
{
    [Authorize]
    [RoutePrefix("api/sampledamageCultive")]
    public class SampleDamageCultiveController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;

        public SampleDamageCultiveController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }
        [HttpPost]
        [Route("list")]
        public IHttpActionResult PrfSampleDamageCultive_L(int TypeCultive, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {

                    return Ok(_freshProductionService.PrfSampleDamageCultive_L(TypeCultive));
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
        [Route("pagination")]
        public IHttpActionResult PrfSampleDamageCultive_P(DataTableRequest alh, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter da = _freshProductionService.PrfSampleDamageCultive_P(alh);
                    return Ok(da);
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
        public IHttpActionResult PrfSampleDamageCultive_Save(PrfSampleDamageCultive alh, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _freshProductionService.PrfSampleDamageCultive_save(alh);
                    return Ok();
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
