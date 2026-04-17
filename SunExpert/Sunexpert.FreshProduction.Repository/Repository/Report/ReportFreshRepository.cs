using System.Data;
using Sunexpert.FreshProduction.Domain.Filter;

namespace Sunexpert.FreshProduction.Repository
{
    //class ReportFreshRepository
    public partial class FreshProductionRepository
    {
        public DataTable PRFMassBalance_Report(ReportFreshFilter obj)
        {
            return _DbContext.PRFMassBalance_Report(obj);
        }
    }
}
