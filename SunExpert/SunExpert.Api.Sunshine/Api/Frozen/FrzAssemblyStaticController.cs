using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/assemblystatic")]
    public class FrzAssemblyStaticController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzAssemblyStaticController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzAssemblyStatic_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _frozenProductionService.FrzAssemblyStatic_P(dtr);
                        return Ok(dta);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzAssemblyStatic_Save(FrzAssemblyStatic fas, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzAssemblyStatic_Save(fas));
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
        [Route("getstatic")]
        public IHttpActionResult get([FromBody] FrzAssemblyStatic fas, int requestID)
        {
            try
            {
                if (fas != null && requestID > 0)
                {
                    if (fas.FasID > 0)
                    {
                        int usrcurrent = base.GetCurrentUserId(HttpContext.Current);
                        if (usrcurrent == requestID)
                        {
                            fas = _frozenProductionService.getFrzAssemblyStatic(fas);
                            return Ok(fas);
                        }
                        else
                            return BadRequest("Credenciales Incorrectas");
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("GetQr")]
        public IHttpActionResult FrzCtnAssemblyStatic_GetQr(FrzAssemblyStaticQrCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzCtnAssemblyStatic_GetQr(obj));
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
        [Route("getcorrelative")]
        public IHttpActionResult getCorrelative([FromBody] FrzAssemblyStatic fas, int requestID)
        {
            try
            {
                if (fas != null && requestID > 0)
                {
                    int usrcurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrcurrent == requestID)
                    {
                        return Ok(_frozenProductionService.getCorrelative(fas));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }

    }
}
