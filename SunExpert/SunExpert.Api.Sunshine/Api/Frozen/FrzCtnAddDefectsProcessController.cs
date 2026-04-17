using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/adddefectsprocess")]
    public class FrzCtnAddDefectsProcessController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzCtnAddDefectsProcessController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzCtnAddDefectsProcess_Save(FrzCtnAddDefectsProcess obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzCtnAddDefectsProcess_Save(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
