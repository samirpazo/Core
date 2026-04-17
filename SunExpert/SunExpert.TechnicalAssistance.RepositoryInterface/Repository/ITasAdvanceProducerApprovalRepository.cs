using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        DataTableAdapter TasAdvanceProducerApproval_P(DataTableRequest dtr);
        TasAdvanceProducerCE TasAdvanceProducerApproval_ByID(TasAdvanceProducerCE dtr);
        DataTableAdapter TasApprovalTransactionListStatus_P(DataTableRequest dtr);
    }
}
