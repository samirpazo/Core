using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/dashboardmaturation")]
    public class FrzDashboardMaturationController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzDashboardMaturationController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }


        #region Obtener el peso por tipo de seleccion flota - fondo
        [HttpPost]
        [Route("weightbytypeselection")]
        public IHttpActionResult FrzDashboardMaturation_WeightByTypeSelection(FrzLotProductionSelectionPalletSendFilter obj, int requestID)
        {
            try
            {

                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzDashboardMaturation_WeightByTypeSelection(obj));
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
        #endregion
    }
}