using System;
using System.Web;
using System.Web.Http;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/articlecategory")]
    public class LgsArticleCategoryController : BaseApiController
    {
        private ILogisticsService _logisticsService;

        public LgsArticleCategoryController(ILogisticsService _logisticsService)
        {
            this._logisticsService = _logisticsService;
        }
        [HttpPost]
        [Route("search")]
        public IHttpActionResult LgsArticleCategorySearch(int areID, string search, int requestID)
        {
            try
            {
                if (search == null) search = "";
                LgsArticleCategoryCE obj = new LgsArticleCategoryCE() { AreID = areID, ArcDescription = search };
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {


                        return Ok(_logisticsService.Lgs_article_category_search(obj));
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
