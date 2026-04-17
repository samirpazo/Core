using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        DataTableAdapter MngParkingPermitPagination(DataTableRequest dt);
        MngParkingPermit MngParkingPermit_Save(MngParkingPermit iss);
        MngParkingPermitCE ValidateAccess(MngParkingPermitCE dt);
        MngParkingPermitCE MngParkingPermit_Document(MngParkingPermitCE dt);

    }
}
