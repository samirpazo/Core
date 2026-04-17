using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/assistancelineoutprocess")]
    public class FrzPackingAssistanceLineOutProcessController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzPackingAssistanceLineOutProcessController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("saveassistance")]
        public IHttpActionResult FrzPackingAssistanceLineOutProcessn_saveassistance(List<FrzPackingAssistanceLineOutProcess> listobj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingAssistanceLineOutProcess_saveassistance(listobj));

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
        public IHttpActionResult FrzPackingAssistanceLineOutProcess_save(FrzPackingAssistanceLineOutProcess obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingAssistanceLineOutProcess_Save(obj));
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
        public IHttpActionResult FrzPackingAssistanceLineOutProcess_savetransfer(List<FrzPackingAssistanceLineOutProcess> obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingAssistanceLineOutProcess_savetransfer(obj));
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
