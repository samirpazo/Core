using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/warehouseentrance")]
    public class WarehouseEntranceController : BaseApiController
    {

        private ITechnicalAssistanceService _technicalAssistanceService;

        public WarehouseEntranceController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }


        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasWarehouseEntrance_Save(TasWarehouseEntrance tcs, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasWarehouseEntrance_Save(tcs));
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


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasWarehouseEntrance_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasWarehouseEntrance_P(dtr);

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


    }
}