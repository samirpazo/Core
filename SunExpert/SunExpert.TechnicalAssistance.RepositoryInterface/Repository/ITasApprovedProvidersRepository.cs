using System.Data;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        DataTableAdapter TasApprovedProviders_P(DataTableRequest dr);
        DataTable TasApprovedProviders_Report(TasApprovedProvidersCE obj);
    }
}
