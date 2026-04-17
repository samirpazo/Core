using System.Collections.Generic;
using Sunexpert.Treasury.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace Sunexpert.Treasury.RepositoryInterface.Repository
{
    public partial interface ITreasuryRepository
    {
        List<TrsPaymentScheduling> TrsPaymentScheduling_L();
        List<TrsScheduledPayments> TrsPaymentScheduling_LP();
        List<TrsPaymentSchedulingDetail> TrsPaymentSchedulingPays_List(int PsgId);
        DataTableAdapter TrsPaymentScheduling_P(DataTableRequest dtr);
    }
}
