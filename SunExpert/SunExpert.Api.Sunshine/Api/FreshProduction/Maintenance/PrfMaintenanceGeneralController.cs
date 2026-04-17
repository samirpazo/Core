using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;


namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/maintenancegeneral")]
    public class PrfMaintenanceGeneralController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;

        public PrfMaintenanceGeneralController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }


        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfMaintenanceGeneral_Save(PrfMaintenanceGeneral obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfMaintenanceGeneral_Save(obj));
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
        public IHttpActionResult PrfMaintenanceGeneral_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = _freshProductionService.PrfMaintenanceGeneral_P(dtr);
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
    }
}