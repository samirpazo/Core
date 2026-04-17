using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        MngOperation MngOperationInsert(MngOperation det, int usrCreate);
        MngOperationCE MngDetractionCE_Validation(int DocumentNumber, int isOperation);

    }
}
