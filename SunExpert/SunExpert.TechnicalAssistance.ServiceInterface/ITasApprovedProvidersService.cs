using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        DataTableAdapter TasApprovedProviders_P(DataTableRequest dt);

        DataTable TasApprovedProviders_Report(TasApprovedProvidersCE obj);

    }
}
