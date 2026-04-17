using SunExpert.Helper.Plugin;
using SunExpert.Quality.Domain.Entity;
using SunExpert.Quality.ServiceInterface;
using System;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.Quality
{
    [Authorize]
    [RoutePrefix("api/QaRawMaterialSupplier")]
    public class QaRawMaterialSupplierController : BaseApiController
    {

        private IQualityService _qualityService;
        public QaRawMaterialSupplierController(IQualityService qualityService)
        {
            _qualityService = qualityService;
        }


        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult QaRawMaterialSupplier_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _qualityService.QaRawMaterialSupplier_P(dtr);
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
        public IHttpActionResult QaRawMaterialSupplier_S(QaRawMaterialSupplier obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _qualityService.QaRawMaterialSupplier_S(obj);
                    return Ok();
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
        //public IHttpActionResult SpcCarrier_L(SpcCarrierFilter obj, int RequestID)
        //{
        //    try
        //    {
        //        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
        //        if (usrCurrent == RequestID)
        //        {
        //            var dta = _qualityService.SpcCarrier_L(obj);
        //            return Ok(dta);
        //        }
        //        else
        //            return BadRequest("Credenciales Incorrectas");
        //    }
        //    catch (Exception e)
        //    {
        //        return BadRequest(e.Message);
        //    }
        //}
    }
}