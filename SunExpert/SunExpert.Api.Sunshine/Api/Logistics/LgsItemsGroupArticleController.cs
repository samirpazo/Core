using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/ItemsGroupArticle")]
    public class LgsItemsGroupArticleController : BaseApiController
    {
        private ILogisticsService _logisticsService;

        public LgsItemsGroupArticleController(ILogisticsService _logisticsService)
        {
            this._logisticsService = _logisticsService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult Pagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _logisticsService.LgsItemsGroupArticle_P(dtr);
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
        public IHttpActionResult save([FromBody] LgsItemsGroupArticle dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        _logisticsService.LgsItemsGroupArticle_Save(dtr);
                        return Ok();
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