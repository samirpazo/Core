using System.Collections.Generic;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;

namespace SunExpert.Security.ServiceInterface
{
    public partial interface ISecurityService
    {
        SecApprovalTransaction SecApprovalTransactionInsert(SecApprovalTransaction ats, int usrCreate);
        SecApprovalTransaction SecApprovalTransactionUpdate(SecApprovalTransaction ats, int usrUpdate);
        SecAlertCE SecApprovalTransactionApproved(SecApprovalTransactionCE obj);
        List<SecApprovalCircuitCE> SecCircuit_ListByTrigger(SecApprovalTransactionCE dt);

    }
}
