using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain;
using SunExpert.Sale.ServiceInterface;
//


namespace SunExpert.Api.Sunshine.Api.Sale
{
    [Authorize]
    [RoutePrefix("api/sleProjectionWeek")]
    public class SleProjectionWeekController : BaseApiController
    {
        private ISaleService _saleService;

        public SleProjectionWeekController(ISaleService _saleService)
        {
            this._saleService = _saleService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult SleProjectionWeekPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _saleService.SleProjectionWeek_P(dtr);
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
        public IHttpActionResult SleProjectionWeek_Save(SleProjectionWeek obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_saleService.SleProjectionWeek_Save(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        //[HttpPost]
        //[Route("list")]
        //public IHttpActionResult ActivityArea_List(int RequestID)
        //{
        //    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
        //    if (usrCurrent == RequestID)
        //    {
        //        List<SUN_CRITERCOBRANZACE> dta = _saleService.SunCobranza_List();
        //        return Ok(dta);
        //    }
        //    else
        //        return BadRequest("Credenciales Incorrectas");
        //}


    }
}