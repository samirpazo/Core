using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public DataTableAdapter TasApprovedProviders_P(DataTableRequest dt)
        {
            return _DbContext.TasApprovedProviders_P(dt);
        }

        public DataTable TasApprovedProviders_Report(TasApprovedProvidersCE obj)
        {
            return _DbContext.TasApprovedProviders_Report(obj);
        }
    }
}
