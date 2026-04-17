using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Web;
using System.Web.Http;


namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/TransportPriceRate")]
    public class TasTransportPriceRateController : BaseApiController
    {

        private ITechnicalAssistanceService _technicalAsistanceService;
        public TasTransportPriceRateController(ITechnicalAssistanceService _technicalAssistanceServis)
        {
            this._technicalAsistanceService = _technicalAssistanceServis;
        }


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasTransportPriceRate_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _technicalAsistanceService.TasTransportPriceRate_P(dtr);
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


        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasTransportPriceRate_S(TasTransportPriceRate obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _technicalAsistanceService.TasTransportPriceRate_S(obj);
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


        [HttpPost]
        [Route("getPricesByLocality")]
        public IHttpActionResult TasTransportGetPricesByLocality(TasTransportGetPriceFilter flt, int requestID)
        {
            try
            {
                int usr = base.GetCurrentUserId(HttpContext.Current);
                if (usr == requestID)
                {
                    var dta = _technicalAsistanceService.TasTransportGetPricesByLocality(flt);
                    return Ok(dta);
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