using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.TechnicalAssistance.Domain.Customize.TasReports;
using SunExpert.TechnicalAssistance.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        List<HarvestJavaQuantityCE> GetHarvestJabaQuantityReport(ChartReportFilter ChartReportFilter);
    }
}
