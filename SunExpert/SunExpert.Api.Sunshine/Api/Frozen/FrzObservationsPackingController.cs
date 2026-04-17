using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/observationpacking")]
    public class FrzObservationsPackingController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzObservationsPackingController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzObservationsPacking_Save(FrzObservationsPacking obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzObservationsPacking_Save(obj));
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
        [Route("pagination")]
        public IHttpActionResult FrzObservationsPacking_P([FromBody] DataTableRequest dtr, int requestID)
        {
            if (dtr != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    DataTableAdapter dta = _frozenProductionService.FrzObservationsPacking_P(dtr);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            else
                return BadRequest("Credenciales Incorrectas");
        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult FrzSubGroup_List(FrzObservationsPacking fas, int requestID)
        {
            try
            {
                if (fas != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzObservationsPacking_List(fas));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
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
