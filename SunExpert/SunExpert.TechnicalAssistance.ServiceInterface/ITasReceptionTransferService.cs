using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        DataTableAdapter TasReceptionTransfer_P(DataTableRequest dt);
        TasReceptionTransfer TasReceptionTransfer_S(TasReceptionTransfer obj);
    }
}
