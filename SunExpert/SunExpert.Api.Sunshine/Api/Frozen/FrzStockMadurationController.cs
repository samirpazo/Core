using System;
using System.Web;
using System.Web.Http;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;


namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/frzstockmaduration")]
    public class FrzStockMadurationController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;

        public FrzStockMadurationController(IFrozenProductionService __frozenProductionService)
        {
            this._frozenProductionService = __frozenProductionService;
        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult FrzStockMaduration_List(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzStockMaduration_List());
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


        #region kardex de maduración
        [HttpPost]
        [Route("kardexmaturation")]
        public IHttpActionResult FrzKardexMaturation_P(DataTableRequest dt, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_frozenProductionService.FrzKardexMaturation_P(dt));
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