using SunExpert.TechnicalAssistance.Domain.Customize.TasReports;
using SunExpert.TechnicalAssistance.Domain.Filter;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/ChartRepport")]
    public class TasChartReportController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;

        public TasChartReportController(ITechnicalAssistanceService technicalAssistanceService)
        {
            _technicalAssistanceService = technicalAssistanceService;
        }

        [HttpPost]
        [Route("GetHarvestJabaQuantityReport")]
        public IHttpActionResult GetHarvestJabaQuantityReport([FromBody] ChartReportFilter filter,int requestID)
        {
            int usrCurrent = GetCurrentUserId(HttpContext.Current);
            if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
            List<HarvestJavaQuantityCE> result = _technicalAssistanceService.GetHarvestJabaQuantityReport(filter);
            return Json(result);
        }
    }
}