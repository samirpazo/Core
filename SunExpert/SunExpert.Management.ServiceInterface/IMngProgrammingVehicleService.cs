using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        #region MngProgrammingVehicle
        MngProgrammingVehicleCE MngProgrammingVehicleCERecord(MngProgrammingVehicleCE obj);
        DataTableAdapter MngProgrammingVehicleCEPagination(DataTableRequest dt);
        DataTableAdapter MngProgrammingVehicleCEControlPagination(DataTableRequest dt);
        MngProgrammingVehicle MngProgrammingVehicleInsert(MngProgrammingVehicle iss, int usrCreate);
        MngProgrammingVehicle MngProgrammingVehicleUpdate(MngProgrammingVehicle iss, int usrUpdate);
        DataTable MngProgrammingVehicleCEReport(MngProgrammingVehicleCE obj);
        #endregion
    }
}
