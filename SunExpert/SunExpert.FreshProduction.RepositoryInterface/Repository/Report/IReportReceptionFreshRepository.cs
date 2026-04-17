using System.Data;
using Sunexpert.FreshProduction.Domain.Customize;


namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        DataTable PrfReport_EntryMaterial(PrfTurnCE obj);
        DataTable PrfReportReceptionFresh_QualityMaterial_R(PrfTurnCE obj);
        DataTable PrfReport_BRIX_R(PrfTurnCE obj);
    }
}
