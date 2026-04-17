using System.Data;
using Sunexpert.FreshProduction.Domain.Customize;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTable PrfReport_EntryMaterial(PrfTurnCE obj);
        DataTable PrfReportReceptionFresh_QualityMaterial_R(PrfTurnCE obj);
        DataTable PrfReport_BRIX_R(PrfTurnCE obj);
    }
}
