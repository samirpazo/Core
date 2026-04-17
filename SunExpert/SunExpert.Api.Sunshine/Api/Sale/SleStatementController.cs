using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Sale
{
    [Authorize]
    [RoutePrefix("api/Statement")]
    public class SleStatementController : BaseApiController
    {
        private ISaleService _saleService;

        public SleStatementController(ISaleService _saleService)
        {
            this._saleService = _saleService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult SleStatement_S(SleStatement obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_saleService.SleStatement_S(obj));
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
        public IHttpActionResult SleStatement_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    DataTableAdapter dta = _saleService.SleStatement_P(dtr);
                    return Ok(dta);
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
    }
}