using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        DataTableAdapter TasAdvanceProducerApproval_P(DataTableRequest dtr);
        TasAdvanceProducerCE TasAdvanceProducerApproval_ByID(TasAdvanceProducerCE dtr);
        SecAlertCE TasAdvanceProducerApproval_SMasive(SecApprovalTransactionCE obj);
        DataTableAdapter TasApprovalTransactionListStatus_P(DataTableRequest dtr);
    }
}
