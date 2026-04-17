using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/transfertruck")]
    public class TransferTruckController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAsistanceService;
        public TransferTruckController(ITechnicalAssistanceService _technicalAssistanceServis)
        {
            this._technicalAsistanceService = _technicalAssistanceServis;
        }

        #region Guardar de transbordos
        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasTransferTruck_Save(TasTransferTruck obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _technicalAsistanceService.TasTransferTruck_Save(obj);
                    return Ok();
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }

        }
        #endregion


        #region Paginado de transbordos
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasTransferTruck_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _technicalAsistanceService.TasTransferTruck_P(dtr);
                        return Ok(da);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Sin Datos");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion

    }
}