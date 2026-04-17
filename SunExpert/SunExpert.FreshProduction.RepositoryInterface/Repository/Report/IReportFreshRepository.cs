using System.Data;
using Sunexpert.FreshProduction.Domain.Filter;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    //class ReportFreshRepository
    public partial interface IFreshProductionRepository
    {
        DataTable PRFMassBalance_Report(ReportFreshFilter obj);
    }
}
