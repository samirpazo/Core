using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/senkglinesprocess")]
    public class FrzCtnSendKgLinesProcessController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzCtnSendKgLinesProcessController(IFrozenProductionService frozenProductionService)
        {
            this._frozenProductionService = frozenProductionService;
        }

        //[HttpPost]
        //[Route("save")]
        //public IHttpActionResult FrzCtnSendKgLinesProcess_Save(FrzCtnSendKgLinesProcess obj, int requestID)
        //{
        //    try
        //    {
        //        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
        //        if (usrCurrent == requestID)
        //        {
        //            return Ok(_frozenProductionService.FrzCtnSendKgLinesProcess_Save(obj));
        //        }
        //        else
        //            return BadRequest("");
        //    }
        //    catch(Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}

        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzCtnSendKgLinesProcess_Save(FrzCtnSendKgLinesProcessCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzCtnSendKgLinesProcess_Save(obj));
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
        [Route("update")]
        public IHttpActionResult FrzCtnSendKgLinesProcess_U(FrzCtnSendKgLinesProcessCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzCtnSendKgLinesProcess_U(obj));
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
        [Route("list")]
        public IHttpActionResult FrzCtnSendKgLinesProcess_List(FrzCtnSendKgLinesProcessCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzCtnSendKgLinesProcess_List(obj));
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        [HttpPost]
        [Route("listRolProcesConfig")]
        public IHttpActionResult FrzCtnLinesProcessConfigHourCondRole_List(FrzCtnLinesProcessConfigHourCondRoleCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzCtnLinesProcessConfigHourCondRole_List(obj));
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }


        [HttpPost]
        [Route("RolProcesConfigsave")]
        public IHttpActionResult FrzCtnLinesProcessConfigHourCondRole_Save(FrzCtnLinesProcessConfigHourCondRole obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _frozenProductionService.FrzCtnLinesProcessConfigHourCondRole_Save(obj);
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

    }
}
