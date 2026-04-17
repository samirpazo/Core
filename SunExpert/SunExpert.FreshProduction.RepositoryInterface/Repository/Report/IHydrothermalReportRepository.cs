using Sunexpert.FreshProduction.Domain;
using System.Data;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        DataTable PrfHydrothermalReport_List(HydrothermalReportCE obj);
    }
}
