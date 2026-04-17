using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/maturebalancepallet")]
    public class FrzMatureBalancePalletController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzMatureBalancePalletController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }


        #region Agregar una particion de un pallet dentro del tunnel
        [Route("save")]
        public IHttpActionResult FrzMatureBalancePallet_Save(FrzMatureBalancePallet obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzMatureBalancePallet_Save(obj));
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


        #region Listar pallets que han sido particionados y pueden ser unidos
        [Route("listpalletpartition")]
        public IHttpActionResult FrzLotProductionSelectionPalletSend_ListPartition(int LlpID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzLotProductionSelectionPalletSend_ListPartition(LlpID));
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
        #endregion


        #region Unir pallets en un solo
        [Route("joinpallets")]
        public IHttpActionResult FrzMatureBalancePallet_JoinPalletsTunnel(FrzMatureBalancePalletFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _frozenProductionService.FrzMatureBalancePallet_JoinPalletsTunnel(obj);
                    return Ok();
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
        #endregion
    }
}