using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/assistancelineinprocess")]
    public class FrzPackingAssistanceLineInProcessController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzPackingAssistanceLineInProcessController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("saveassistance")]
        public IHttpActionResult FrzPackingAssistanceLineInProcessn_saveassistance(List<FrzPackingAssistanceLineInProcess> listobj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingAssistanceLineInProcess_saveassistance(listobj));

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
        public IHttpActionResult FrzPackingAssistanceLineInProcess_save(FrzPackingAssistanceLineInProcess obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingAssistanceLineInProcess_Save(obj));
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
        [Route("savetransfer")]
        public IHttpActionResult FrzPackingAssistanceLineInProcess_savetransfer(List<FrzPackingAssistanceLineInProcess> obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingAssistanceLineInProcess_savetransfer(obj));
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
