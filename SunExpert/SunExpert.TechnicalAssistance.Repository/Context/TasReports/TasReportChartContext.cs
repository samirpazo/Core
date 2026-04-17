using SunExpert.Framework.Sql;
using SunExpert.TechnicalAssistance.Domain.Customize.TasReports;
using SunExpert.TechnicalAssistance.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public List<HarvestJavaQuantityCE> GetHarvestJabaQuantityReport(ChartReportFilter filter)
        {
            try
            {
                var reader = SqlHelper.ExecuteDataReader(this, "TasReportChart_GetHarvestJabaQuantityReport",
                SqlHelper.SqlParameter("@StartDate", filter.StartDate),
                SqlHelper.SqlParameter("@EndDate", filter.EndDate)
                );
                List<HarvestJavaQuantityCE> list = ObjContext.Translate<HarvestJavaQuantityCE>(reader).ToList();
                return list;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
