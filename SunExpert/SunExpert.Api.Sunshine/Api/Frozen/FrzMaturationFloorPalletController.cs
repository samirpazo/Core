using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/frzmaturationfloorpallet")]
    public class FrzMaturationFloorPalletController : BaseApiController
    {

        private IFrozenProductionService _frozenProductionService;

        public FrzMaturationFloorPalletController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }


        #region paginar las parihuelas que ya salieron de camara, tunel, ambiente o californiano
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzMaturationFloorPallet_P(DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _frozenProductionService.FrzMaturationFloorPallet_P(dtr);
                        return Ok(dta);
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
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion

    }
}