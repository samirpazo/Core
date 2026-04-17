using System.Data;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTable PrfHydrothermalReport_List(HydrothermalReportCE obj)
        {
            return _DbContext.PrfHydrothermalReport_List(obj);
        }
    }
}
