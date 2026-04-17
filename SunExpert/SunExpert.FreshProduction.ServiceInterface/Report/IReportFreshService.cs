using System.Data;
using Sunexpert.FreshProduction.Domain.Filter;

namespace SunExpert.FreshProduction.ServiceInterface
{
    //class ReportFreshService
    public partial interface IFreshProductionService
    {
        DataTable PRFMassBalance_Report(ReportFreshFilter obj);
    }
}
