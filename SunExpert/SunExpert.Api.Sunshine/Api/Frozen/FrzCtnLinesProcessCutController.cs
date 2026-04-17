using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/frzctnlinesprocesscut")]
    public class FrzCtnLinesProcessCutController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzCtnLinesProcessCutController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzCtnLinesProcessCut_Save(List<FrzCtnLinesProcessCutCE> obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    /* foreach(FrzCtnLinesProcessCut item in obj)
                     {*/
                    _frozenProductionService.FrzCtnLinesProcessCut_Save(obj);
                    //}
                    return Ok();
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
        [HttpPost]
        [Route("outputweihgtconditioned")]
        public IHttpActionResult FrzCtnOutputWeihgtConditioned(FrzCtnLinesProcessCutCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzCtnOutputWeihgtConditioned(obj));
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
