using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/FrzChamberDispatchPicking")]
    public class FrzChamberDispatchPickingController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzChamberDispatchPickingController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult FrzChamberPrePacking_Dispatch(FrzChamberPrePackingCE fas, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzChamberPrePacking_Dispatch(fas));
                }
                else
                    return BadRequest("");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("saveDetail")]
        public IHttpActionResult FrzChamberDispatchByPicking_I(FrzChamberDispatchPickingCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzChamberDispatchByPicking_I(obj));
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