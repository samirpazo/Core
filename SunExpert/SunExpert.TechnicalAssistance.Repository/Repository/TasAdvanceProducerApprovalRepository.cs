using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public DataTableAdapter TasAdvanceProducerApproval_P(DataTableRequest dtr)
        {
            return _DbContext.TasAdvanceProducerApproval_P(dtr);
        }
        public TasAdvanceProducerCE TasAdvanceProducerApproval_ByID(TasAdvanceProducerCE dtr)
        {
            return _DbContext.TasAdvanceProducerApproval_ByID(dtr);
        }

        public DataTableAdapter TasApprovalTransactionListStatus_P(DataTableRequest dtr)
        {
            return _DbContext.TasApprovalTransactionListStatus_P(dtr);
        }

    }
}
