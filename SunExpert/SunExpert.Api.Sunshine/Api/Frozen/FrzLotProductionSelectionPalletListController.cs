using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/lotproductionselectionpalletList")]
    public class FrzLotProductionSelectionPalletListController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzLotProductionSelectionPalletListController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("saveDiscart")]
        public IHttpActionResult FrzLotProductionSelectionPallet_Save(List<FrzLotProductionSelectionPallet> obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzLotProductionSelectionPalletList_Save(obj));
                }
                else
                {

                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
    }
}