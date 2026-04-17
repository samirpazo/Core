using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/FrzPackingLinesProcessPause")]
    public class FrzPackingLinesProcessPauseController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzPackingLinesProcessPauseController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }


        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzPackingLinesProcessPause_Save(FrzPackingLinesProcessPause obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingLinesProcessPause_Save(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion

        #region Ulimta estado de la linea
        [HttpPost]
        [Route("lastPauseline")]
        public IHttpActionResult FrzPackingLinesProcessPause_LastPauseByLine(FrzPackingLinesProcessPauseCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingLinesProcessPause_LastPauseByLine(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion
    }
}