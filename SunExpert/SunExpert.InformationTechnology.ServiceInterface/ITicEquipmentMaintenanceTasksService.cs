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
        DataTableAdapter TicEquipmentMaintenanceTasks_P(DataTableRequest obj);
        bool TicEquipmentMaintenanceTasks_UpdateStatus(TicEquipmentMaintenanceChangeStatus obj);
        TicEquipmentMaintenanceReport TicEquipmentMaintenanceReport_I(TicEquipmentMaintenanceReport obj);
        TicEquipmentMaintenanceDetailReprogram TicEquipmentMaintenanceDetailReprogram_I(TicEquipmentMaintenanceDetailReprogram obj);
        TicEquipmentMaintenanceReportByIdCE TicEquipmentMaintenance_GetReportByID(int EmdID);
        List<TicEquipmentMaintenanceReprogramByIdCE> TicEquipmentMaintenance_GetReprogramByID(int EmdID);
        TicEquipmentMaintenanceDetailReportCE TicEquipmentMaintenanceDetail_Report(int EmdID);
    }
}
