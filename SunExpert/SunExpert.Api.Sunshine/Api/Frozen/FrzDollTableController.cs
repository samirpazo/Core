using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/frzdolltable")]
    public class FrzDollTableController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzDollTableController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzDollTable_Save(FrzDollTable obj, int requestID)
        {
            try
            {


                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzDollTable_Save(obj));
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
        #endregion

        [HttpPost]
        [Route("list")]
        public IHttpActionResult FrzDollTable_List(FrzDollTableFilter fil, int requestID)
        {
            try
            {
                if (fil != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzDollTable_List(fil));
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











    }
}
