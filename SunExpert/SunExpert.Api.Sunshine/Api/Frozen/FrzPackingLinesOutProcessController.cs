
using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{

    [Authorize]
    [RoutePrefix("api/FrzPackingLinesOutProcess")]
    public class FrzPackingLinesOutProcessController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzPackingLinesOutProcessController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }


        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzPackingLinesOutProcess_Save(FrzPackingLinesOutProcess obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingLinesOutProcess_Save(obj));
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
        [Route("listLineas")]
        public IHttpActionResult FrzPackingLinesOutFree_L(FrzPackingLinesOutProcessCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingLinesOutFree_L(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        /* [HttpPost]
         [Route("listLineasAll")]
         public IHttpActionResult FrzPackingLinesOutAll_L(FrzPackingLinesOutProcessCE obj, int requestID)
         {
             try
             {
                 int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                 if (usrCurrent == requestID)
                 {
                     return Ok(_frozenProductionService.FrzPackingLinesOutAll_L(obj));
                 }
                 else
                     return BadRequest("Credenciales Incorrectas");
             }
             catch (Exception e)
             {
                 return BadRequest(e.Message);
             }
         }*/




    }
}