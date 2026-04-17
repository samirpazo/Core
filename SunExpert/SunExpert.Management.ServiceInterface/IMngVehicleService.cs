using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.Domain.Customize;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        #region MngVehicle
        DataTableAdapter MngVehicleCEPagination(DataTableRequest dt);
        MngVehicle MngVehicleInsert(MngVehicle iss, int usrCreate);
        MngVehicle MngVehicleUpdate(MngVehicle iss, int usrUpdate);
        MngVehicleCE MngVehicleCERecord(MngVehicleCE obj);
        List<MngVehicleCE> MngVehicleCEList(MngVehicleCE obj);
        DataTable MngVehicle_R(MngVehicleCE obj);
        MngVehicleCE MngVehicleCE_searchVehPlate(MngVehicleCE obj);

        List<MngVehicleSoatResponseCE> MngVehicleVerifySoatApi(string plate);
        string MngVehicleTokenSoatApi();

        #endregion
    }
}
