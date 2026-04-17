using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/packinglinesinprocess")]
    public class FrzPackingLinesInProcessController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzPackingLinesInProcessController(IFrozenProductionService frozenProductionService)
        {
            this._frozenProductionService = frozenProductionService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzPackingLinesInProcess_Save(FrzPackingLinesInProcess obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingLinesInProcess_Save(obj));
                }
                else
                {
                    return BadRequest("");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult FrzPackingLinesInProcess_L(FrzPackingLinesInProcess obj, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingLinesInProcess_L(obj));
                }
                else
                {
                    return BadRequest("credenciales incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
