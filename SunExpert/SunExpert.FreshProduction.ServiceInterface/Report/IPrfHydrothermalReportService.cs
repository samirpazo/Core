using System.Data;
using Sunexpert.FreshProduction.Domain;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTable PrfHydrothermalReport_List(HydrothermalReportCE obj);
    }
}
