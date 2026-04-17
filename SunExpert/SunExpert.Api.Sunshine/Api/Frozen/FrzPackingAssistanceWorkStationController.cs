using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/assistanceworkstation")]
    public class FrzPackingAssistanceWorkStationController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzPackingAssistanceWorkStationController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("saveassistance")]
        public IHttpActionResult FrzPackingAssistanceWorkStation_saveassistance(List<FrzPackingAssistanceWorkStation> listobj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingAssistanceWorkStation_saveassistance(listobj));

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
        [Route("saveroll")]
        public IHttpActionResult FrzPackingAssistanceWorkStation_save(FrzPackingAssistanceWorkStation obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingAssistanceWorkStation_Save(obj));
                }
                else
                    return BadRequest("");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
