using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/sendsealedbags")]
    public class FrzPackingSealedBagsController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzPackingSealedBagsController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzPackingSealedBags_P([FromBody] DataTableRequest dtr, int requestID)
        {
            if (dtr != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    DataTableAdapter dta = _frozenProductionService.FrzPackingSealedBags_P(dtr);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            else
                return BadRequest("Credenciales Incorrectas");
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzPackingSealedBags_Save(List<FrzPackingSealedBags> obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingSealedBags_Save(obj));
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
        public IHttpActionResult FrzPackingSealedBags_L(FrzPackingSealedBags obj, int requestID)
        {
            if (requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    return Ok(_frozenProductionService.FrzPackingSealedBags_L(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            else
                return BadRequest("Credenciales Incorrectas");
        }

        [HttpPost]
        [Route("listreempaque")]
        public IHttpActionResult FrzPackingSealedBags_L_Reempaque(FrzPackingSealedBags obj, int requestID)
        {
            if (requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    return Ok(_frozenProductionService.FrzPackingSealedBags_L_Reempaque());
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            else
                return BadRequest("Credenciales Incorrectas");
        }

        //[HttpPost]
        //[Route("gettypepacking")]
        //public IHttpActionResult getTypePacking(GenDefinitionDetailCE obj, int requestID)
        //{
        //    if (requestID > 0)
        //    {
        //        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

        //        if (usrCurrent == requestID)
        //        {

        //            return Ok(_frozenProductionService.getTypePacking(obj));
        //        }
        //        else
        //            return BadRequest("Credenciales Incorrectas");
        //    }
        //    else
        //        return BadRequest("Credenciales Incorrectas");
        //}

        //[HttpPost]
        //[Route("savereempaque")]
        //public IHttpActionResult FrzPackingSealedBags_SaveReempaque(List<FrzIncomePalletRepackingCE> obj, int requestID)
        //{
        //    try
        //    {
        //        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
        //        if (usrCurrent == requestID)
        //        {
        //            return Ok(_frozenProductionService.FrzPackingSealedBags_SaveReempaque(obj));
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
