using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        DataTableAdapter TasPaymentScheduling_P(DataTableRequest dr);
        List<TasPaymentScheduling> TasPaymentScheduling_L();
        List<TasScheduledPayments> TasPaymentScheduling_LR(int RcfID);
        TasScheduledPayments TasScheduledPayments_S(TasScheduledPayments data);
        TasScheduledPaymentsData TasScheduledPayments_SD(TasScheduledPaymentsData data);
    }
}
