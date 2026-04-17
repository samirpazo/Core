using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Sale
{
    [Authorize]
    [RoutePrefix("api/configurationcost")]
    public class ConfigurationCostController : BaseApiController
    {
        private ISaleService _saleService;
        public ConfigurationCostController(ISaleService _saleService)
        {
            this._saleService = _saleService;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult ConfigurationCost_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _saleService.ConfigurationCost_P(dtr);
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
        public IHttpActionResult ConfigurationCost_S(SleConfigurationCost obj, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);
                if (requestID == usrCurrent)
                {
                    return Ok(_saleService.ConfigurationCost_S(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
