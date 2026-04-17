using System.Data;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    //public class ReportFreshContext
    public partial class FreshProductionContext
    {
        public DataTable PRFMassBalance_Report(ReportFreshFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "PRFMassBalance_Report");
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
    }
}
