using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/FrzConfigTunnelStatus")]
    public class FrzConfigTunnelStatusController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzConfigTunnelStatusController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzConfigTunnelStatus_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _frozenProductionService.FrzConfigTunnelStatus_P(dtr);
                        return Ok(dta);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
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
        [Route("save")]
        public IHttpActionResult FrzConfigTunnelStatus_Save(FrzConfigTunnelStatus obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzConfigTunnelStatus_Save(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        //[HttpPost]
        //[Route("list")]
        //public IHttpActionResult FrzConfigTunnelStatus_L(FrzConfigTunnelStatusCE obj, int requestID)
        //{
        //    try
        //    {
        //        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
        //        if (usrCurrent == requestID)
        //        {
        //            return Ok(_frozenProductionService.FrzConfigTunnelStatus_L(obj));
        //        }
        //        else
        //            return BadRequest("Credenciales Incorrectas");
        //    }
        //    catch (Exception e)
        //    {
        //        return BadRequest(e.Message);
        //    }
        //}
    }
}