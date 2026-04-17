using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        DataTableAdapter TasPaymentScheduling_P(DataTableRequest dt);
        List<TasPaymentScheduling> TasPaymentScheduling_L();
        List<TasScheduledPayments> TasPaymentScheduling_LR(int RcfID);

    }

}
