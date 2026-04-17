using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {

        DataTableAdapter TasWeeklyProjection_P(DataTableRequest dt);
        List<TasWeeklyProjectionCE> TasWeeklyProjection_RealVsExpected(int? CmaID = null, int? FltID = null, int? Year = null);

        TasAsignmentSuperviceForemanCE FilterSupervice_List(string DocumentNumber);
        DataTable TasWeeklyProjectionReportExcel(DataTableRequest dtr);
        TasWeeklyProjectionLoteCampaignCE TasWeeklyProjection_LoteCampaign(int FltID, int? CmaID);

    }
}
