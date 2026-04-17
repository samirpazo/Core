using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public DataTableAdapter TasWeeklyProjection_P(DataTableRequest dt)
        {
            return _DbContext.TasWeeklyProjection_P(dt);
        }
        public List<TasWeeklyProjectionCE> TasWeeklyProjection_RealVsExpected(int? CmaID = null, int? FltID = null, int? Year = null)
        {
            return _DbContext.TasWeeklyProjection_RealVsExpected(CmaID, FltID, Year);
        }

        public TasAsignmentSuperviceForemanCE FilterSupervice_List(string DocumentNumber)
        {
            return _DbContext.FilterSupervice_List(DocumentNumber);
        }

        public DataTable TasWeeklyProjectionReportExcel(DataTableRequest dtr)
        {
            return _DbContext.TasWeeklyProjectionReportExcel(dtr);
        }

        public TasWeeklyProjectionLoteCampaignCE TasWeeklyProjection_LoteCampaign(int FltID, int? CmaID)
        {
            return _DbContext.TasWeeklyProjection_LoteCampaign( FltID, CmaID);
        }



    }
}