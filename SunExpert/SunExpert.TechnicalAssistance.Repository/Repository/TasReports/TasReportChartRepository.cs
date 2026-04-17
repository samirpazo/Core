using SunExpert.TechnicalAssistance.Domain.Customize.TasReports;
using SunExpert.TechnicalAssistance.Domain.Filter;
using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public List<HarvestJavaQuantityCE> GetHarvestJabaQuantityReport(ChartReportFilter filter)
        {
            try
            {
                List<HarvestJavaQuantityCE> list = _DbContext.GetHarvestJabaQuantityReport(filter);
                return list;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
