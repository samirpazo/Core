using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{

    [Authorize]
    [RoutePrefix("api/PrfBrixDetail")]
    public class PrfBrixDetailController : BaseApiController
    {
        private readonly IFreshProductionService _freshproductionService;

        public PrfBrixDetailController(IFreshProductionService freshproductionService)
        {
            _freshproductionService = freshproductionService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfBrixDetail_S([FromBody] PrfBrixDetail brixDetail,
                                                                             int requestID)
        {
            try
            {

                if (brixDetail != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        brixDetail.UsrCreateID = requestID;
                        brixDetail.UsrUpdateID = requestID;

                        return Ok(_freshproductionService.PrfBrixDetail_S(brixDetail));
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
        [Route("saveHead")]
        public IHttpActionResult PrfBrix_S([FromBody] PrfBrix brix, int requestID)
        {
            try
            {

                if (brix != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_freshproductionService.PrfBrix_S(brix));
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
        public IHttpActionResult PrfBrixDetail_L([FromBody] PrfBrixDetail bd,
                                                                           int requestID)
        {
            try
            {

                if (bd != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        bd.UsrCreateID = requestID;
                        bd.UsrUpdateID = requestID;

                        return Ok(_freshproductionService.PrfBrixDetail_ALL_L(bd.RcfID.Value, bd.NtpIDForeman.Value));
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
    }
}