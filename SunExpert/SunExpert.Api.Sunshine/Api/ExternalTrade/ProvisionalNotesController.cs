using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.ExternalTrade
{
    [Authorize]
    [RoutePrefix("api/ProvisionalNotes")]
    public class ProvisionalNotesController : BaseApiController
    {
        private IExternalTradeService _externalTradeService;
        public ProvisionalNotesController(IExternalTradeService _externalTradeService)
        {
            this._externalTradeService = _externalTradeService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult ProvisionalNotes_Save([FromBody] List<ExtProvisionalNotes> obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var dta = _externalTradeService.ExtProvisionalNotes_save(obj);
                    return Ok(obj);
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
