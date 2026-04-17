using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/changetunnelmaturation")]
    public class FrzChangeMaturationController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzChangeMaturationController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("savetunnel")]
        public IHttpActionResult FrzChangeMaduration_Save(int IDMaturation, int requestID, int IDPallet, int type, int LlpID, int TypeStateMp = 0, int TypeCultive = 0, int VrtID = 0)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzChangeMaduration_Save(IDMaturation, IDPallet, type, LlpID, requestID, TypeStateMp, TypeCultive, VrtID));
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
        [Route("savetunnelgroup")]
        public IHttpActionResult FrzChangeMaduration_Save_Group(List<FrzMaturationTunnelPalletCE> objs, int IDPallet, int type, int requestID, int TypeStateMp)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzChangeMaduration_Save_Group(objs, IDPallet, type, requestID, TypeStateMp));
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
