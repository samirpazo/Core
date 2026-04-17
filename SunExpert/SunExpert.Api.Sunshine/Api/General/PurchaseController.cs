using System;
using System.Web;
using System.Web.Http;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api/general/genpurchase")]
    public class PurchaseController : BaseApiController
    {
        IGeneralService _generalService;
        public PurchaseController(IGeneralService generalService)
        {
            _generalService = generalService;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult GenPurchase_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    return Ok(_generalService.GenPurchase_P(dtr));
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
