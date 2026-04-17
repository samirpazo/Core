using System.Data;
using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTable PrfReport_EntryMaterial(PrfTurnCE obj)
        {
            return _DbContext.PrfReport_EntryMaterial(obj);
        }
        public DataTable PrfReportReceptionFresh_QualityMaterial_R(PrfTurnCE obj)
        {
            return _DbContext.PrfReportReceptionFresh_QualityMaterial_R(obj);
        }
        public DataTable PrfReport_BRIX_R(PrfTurnCE obj)
        {
            return _DbContext.PrfReport_BRIX_R(obj);
        }
    }
}
