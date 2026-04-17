using System;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/lotdiscartbrix")]

    public class LotDiscartBrixController : BaseApiController
    {

        private IFreshProductionService _freshProductionService;

        public LotDiscartBrixController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfLotDiscartBrix_S(PrfLotDiscartBrix ldb, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfLotDiscartBrix_S(ldb));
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
        [Route("list")]
        public IHttpActionResult PrfLotDiscartBrix_L(int RcfID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    PrfLotDiscartBrixCE ldb = _freshProductionService.PrfLotDiscartBrix_L(RcfID);
                    return Ok(ldb);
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