using SunExpert.TechnicalAssistance.Domain.Customize.TasReports;
using SunExpert.TechnicalAssistance.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        List<HarvestJavaQuantityCE> GetHarvestJabaQuantityReport(ChartReportFilter chartReportFilter);
    }
}
