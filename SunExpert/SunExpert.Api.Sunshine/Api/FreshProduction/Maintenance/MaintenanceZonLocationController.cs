using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Entity.Maintenance;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction.Maintenance
{
    [Authorize]
    [RoutePrefix("api/maintenancezonlocation")]
    public class MaintenanceZonLocationController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;

        public MaintenanceZonLocationController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult MaintenanceZonLocation_Save(MaintenanceZonLocation obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.MaintenanceZonLocation_Save(obj));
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
        public IHttpActionResult MaintenanceZonLocation_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = _freshProductionService.MaintenanceZonLocation_P(dtr);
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
