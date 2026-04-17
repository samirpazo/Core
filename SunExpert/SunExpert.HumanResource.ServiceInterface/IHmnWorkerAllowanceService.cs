using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.Security.Domain;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnWorkerAllowanceByPagination(DataTableRequest dtr);
        HmnWorkerAllowanceCE HmnWorkerAllowanceCERecord(HmnWorkerAllowanceCE obj);
        HmnWorkerAllowance HmnWorkerAllowanceInsert(HmnWorkerAllowance wac, int usrCreate);
        HmnWorkerAllowance HmnWorkerAllowanceUpdate(HmnWorkerAllowance wac, int usrUpdate);
        DataTable HmnWorkerAllowanceReportReceive(HmnWorkerAllowanceCE obj);
        HmnWorkerAllowanceCE HmnWorkerAllowanceCE_Document(string PrsDocumentNumber, int UsrID, string Date, byte TypeIncident);

        #region MedicRest
        HmnMedicRest HmnMedicRestInsert(HmnMedicRest mdr, int usrCreate);
        HmnMedicRest HmnMedicRestUpdate(HmnMedicRest mdr, int usrUpdate);
        #endregion
        SecOption HmnWorkerAllowanceCE_VerificationOption(SecOption obj, int requestID);
    }
}
