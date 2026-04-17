using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/frzdamagejaba")]
    public class FrzDamageJabaController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzDamageJabaController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }


        #region  #region Listar todas las jabas dañadas
        [HttpPost]
        [Route("list")]
        public IHttpActionResult FrzDamageJaba_L(FrzDamageJabaCE obj, int requestID)
        {

            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzDamageJaba_L(obj));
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


        #region Listar todos los lotes recepcionados filtrado por fechas
        [HttpPost]
        [Route("listreceptionfrozen")]
        public IHttpActionResult FrzDamageJaba_ListReceptionFrozen(FrzReceptionFrozenFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_frozenProductionService.FrzDamageJaba_ListReceptionFrozen(obj));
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



        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzDamageJaba_Save(FrzDamageJaba obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzDamageJaba_Save(obj));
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