//using Microsoft.Office.Interop.Word;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.Service;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;


namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/ConfigurationPriceTransport")]
    public class TasConfigurationPriceTransportController : BaseApiController
    {

        private ITechnicalAssistanceService _technicalAsistanceService;
        public TasConfigurationPriceTransportController(ITechnicalAssistanceService _technicalAssistanceServis)
        {
            this._technicalAsistanceService = _technicalAssistanceServis;
        }


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasConfigurationPriceTransport_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _technicalAsistanceService.TasConfigurationPriceTransport_P(dtr);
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
        public IHttpActionResult TasConfigurationPriceTransport_S(TasConfigurationPriceTransport obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _technicalAsistanceService.TasConfigurationPriceTransport_S(obj);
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
        [Route("TasTransportGetPrice")]
        public IHttpActionResult TasTransportGetPrice(TasTransportGetPriceFilter flt, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    TasTransportGetPriceCE obj = _technicalAsistanceService.TasTransportGetPrice(flt);
                    return Ok(obj);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}