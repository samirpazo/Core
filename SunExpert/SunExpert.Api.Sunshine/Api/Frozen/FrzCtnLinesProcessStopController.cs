using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/frzctnlineasprocessstop")]
    public class FrzCtnLinesProcessStopController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzCtnLinesProcessStopController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzCtnLinesProcessStop_Save(FrzCtnLinesProcessStop obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzCtnLinesProcessStop_Save(obj));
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
        [Route("lasstopbyline")]
        public IHttpActionResult FrzCtnLinesProcessStop_LastStopByLine(FrzCtnLinesProcessStopCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzCtnLinesProcessStop_LastStopByLine(obj));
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
