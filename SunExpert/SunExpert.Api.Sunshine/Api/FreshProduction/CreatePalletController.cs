using System;
using System.Web;
using System.Web.Http;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/createpallet")]
    public class CreatePalletController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;
        public CreatePalletController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfCreatePallet_Pagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _freshProductionService.PrfCreatePallet_P(dtr);
                        return Ok();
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
    }
}
