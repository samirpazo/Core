using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {
        DataTableAdapter TicEquipmentMaintenance_P(DataTableRequest obj);
        DataTableAdapter TicEquipmentMaintenanceDetail_P(DataTableRequest obj);
        TicEquipmentMaintenanceGroup TicEquipmentMaintenance_I(TicEquipmentMaintenanceGroup obj);
        List<TicEquipmentMaintenanceListCE> TicEquipmentMaintenance_L(TicEquipmentMaintenanceListFilter obj);
        List<TicEquipmentMaintenanceByIdCE> TicEquipmentMaintenance_GetMaintenanceByID(int TemID);
        bool TicEquipmentMaintenance_D(int TemID);
        List<TicEquipmentMaintenanceGroupDetailCE> TicEquipmentMaintenanceGroup_Detail(int EmgID);
        List<TicEquipmentMaintenanceDetailReprograListCE> TicEquipmentMaintenanceDetailReprogram_List(int EmgID);

    }
}
