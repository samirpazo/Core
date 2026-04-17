using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        MngParkingPermitRegister MngParkingPermitRegister_Save(MngParkingPermitRegister iss);
        DataTableAdapter MngParkingPermitRegister_P(DataTableRequest dt);
        DataTable ReportPDF(MngParkingPermitRegisterCE ppr);
    }
}
