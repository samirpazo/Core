using SunExpert.TechnicalAssistance.Domain.Customize.TasReports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        
        public List<HarvestJavaQuantityCE> GetHarvestJabaQuantityReport(Domain.Filter.ChartReportFilter filter)
        {
            List<HarvestJavaQuantityCE> list = new List<HarvestJavaQuantityCE>();
            using (RepositoryInterface.ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.GetHarvestJabaQuantityReport(filter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
    }
}
