using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;


namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/FrzTechnicalspecificationsByCultive")]
    public class FrzTechnicalspecificationsByCultiveController : BaseApiController
    {

        private IFrozenProductionService _frozenProductionService;

        public FrzTechnicalspecificationsByCultiveController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        #region METODO PARA GUARDAR O ACTUALIZAR

        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzTechnicalspecificationsByCultive_Save(FrzTechnicalspecificationsByCultive obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzTechnicalspecificationsByCultive_Save(obj));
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



        #region TRAE LAS ESPECIFICACIONES TECNICAS POR TIPO DE CULTIVO 

        [HttpPost]
        [Route("listByCultive")]
        public IHttpActionResult FrzTechnicalspecificationsByCultive_List(FrzTechnicalspecificationsByCultiveCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzTechnicalspecificationsByCultive_L(obj));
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

        #endregion






    }
}