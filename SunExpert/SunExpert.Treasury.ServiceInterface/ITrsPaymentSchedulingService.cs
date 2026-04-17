using System.Collections.Generic;
using Sunexpert.Treasury.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.Treasury.ServiceInterface
{
    public partial interface ITreasuryService
    {
        List<TrsPaymentScheduling> TrsPaymentScheduling_L();
        List<TrsScheduledPayments> TrsPaymentScheduling_LP();
        DataTableAdapter TrsPaymentScheduling_P(DataTableRequest dtr);
        List<TrsPaymentSchedulingDetail> TrsPaymentSchedulingPays_List(int PsgId);
        TrsPaymentScheduling TrsPaymentScheduling_S(TrsPaymentScheduling obj);
    }
}

