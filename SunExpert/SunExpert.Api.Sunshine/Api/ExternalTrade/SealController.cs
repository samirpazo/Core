using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.ExternalTrade
{
    [Authorize]
    [RoutePrefix("api/seal")]
    public class SealController : BaseApiController
    {
        private IExternalTradeService _externalTradeService;
        public SealController(IExternalTradeService _externalTradeService)
        {
            this._externalTradeService = _externalTradeService;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult ExtSeal_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _externalTradeService.ExtSeal_P(dtr);
                        return Ok(da);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Paginación Incorrecta");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult ExtSeal_S(ExtSeal obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_externalTradeService.ExtSeal_S(obj));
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
        [Route("getSealNumber")]
        public IHttpActionResult ExtSeal_search(string search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<ExtSealCE> dta = _externalTradeService.ExtSeal_search(search);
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