using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Sale
{
    [Authorize]
    [RoutePrefix("api/slesaleprogram")]
    public class SleSaleProgramController : BaseApiController
    {
        private ISaleService _saleService;

        public SleSaleProgramController(ISaleService _saleService)
        {
            this._saleService = _saleService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult SleSaleProgram_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _saleService.SleSaleProgram_P(dtr);
                        return Ok(dta);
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


        [HttpPost]
        [Route("list")]
        public IHttpActionResult SleSaleProgram_L(int SpgWeek, int requestID)
        {
            try
            {
                if (SpgWeek != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        List<SleSaleProgramCE> dta = _saleService.SleSaleProgram_L(SpgWeek);
                        return Ok(dta);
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

        [HttpPost]
        [Route("save")]
        public IHttpActionResult SleSaleProgram_S(SleSaleProgram obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_saleService.SleSaleProgram_S(obj));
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