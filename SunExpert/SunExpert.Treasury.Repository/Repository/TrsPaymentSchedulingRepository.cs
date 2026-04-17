using System.Collections.Generic;
using Sunexpert.Treasury.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace Sunexpert.Treasury.Repository
{
    public partial class TreasuryRepository
    {
        public List<TrsPaymentScheduling> TrsPaymentScheduling_L()
        {
            return _DbContext.TrsPaymentScheduling_L();
        }
        public List<TrsScheduledPayments> TrsPaymentScheduling_LP()
        {
            return _DbContext.TrsPaymentScheduling_LP();
        }
        public DataTableAdapter TrsPaymentScheduling_P(DataTableRequest dtr)
        {
            return _DbContext.TrsPaymentScheduling_P(dtr);
        }
        public List<TrsPaymentSchedulingDetail> TrsPaymentSchedulingPays_List(int PsgId)
        {
            return _DbContext.TrsPaymentSchedulingPays_List(PsgId);
        }
    }
}
