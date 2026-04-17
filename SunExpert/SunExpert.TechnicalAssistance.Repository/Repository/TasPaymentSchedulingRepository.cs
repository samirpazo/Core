using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public DataTableAdapter TasPaymentScheduling_P(DataTableRequest dt)
        {
            return _DbContext.TasPaymentScheduling_P(dt);
        }

        public List<TasPaymentScheduling> TasPaymentScheduling_L()
        {
            return _DbContext.TasPaymentScheduling_L();
        }

        public List<TasScheduledPayments> TasPaymentScheduling_LR(int RcfID)
        {
            return _DbContext.TasPaymentScheduling_LR(RcfID);
        }
    }
}
