
using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/dollProccess")]
    public class FrzDollProccessController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzDollProccessController(IFrozenProductionService frozenProductionService)
        {
            _frozenProductionService = frozenProductionService;

        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzDollProccess_Save(FrzDollProccess obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzDollProccess_Save(obj));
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
        [Route("palletGoing")]
        public IHttpActionResult FrzDollProccess_palletGoing(FrzDollProccessFilterPalletCE filter, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzDollProccess_palletGoing(filter));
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
        [Route("list")]
        public IHttpActionResult FrzDollProccess_L(FrzDollProccessFilterPalletCE filter, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzDollProccess_L(filter));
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
        [Route("listStorage")]
        public IHttpActionResult FrzDollProccess_Storage_L(FrzDollProccessCE fil, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzDollProccess_Storage_L(fil));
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
        [Route("listDollFilter")]
        public IHttpActionResult FrzCtnDollTable_Filter(FrzDollProccessCE fil, int requestID)
        {
            try
            {
                if (fil != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzCtnDollTable_Filter(fil));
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
        [Route("saveposition")]
        public IHttpActionResult savePosition(FrzDollProccessCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.savePosition(obj));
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

        //[HttpPost]
        //[Route("savepositionSelectGreen")]
        //public IHttpActionResult savepositionSelectGreen(int DlpID, int requestID)
        //{
        //    try
        //    {
        //        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

        //        if (usrCurrent == requestID)
        //        {
        //            return Ok(_frozenProductionService.savepositionSelectGreen(obj));
        //        }
        //        else
        //        {
        //            return BadRequest("Credenciales Incorrectas");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.GetBaseException().Message);
        //    }
        //}

        [HttpPost]
        [Route("getdlpcodbase")]
        public IHttpActionResult getDlpCodBase(FrzDollProccessCE fil, int requestID)
        {
            try
            {
                if (fil != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.getDlpCodBase(fil));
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
        [Route("saveDiscard")]
        public IHttpActionResult FrzDollProccess_saveDiscard(FrzDollProccessCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzDollProccess_saveDiscard(obj));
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
    }
}