using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {
        DataTableAdapter TicEquipmentMaintenanceTasks_P(DataTableRequest obj);
        bool TicEquipmentMaintenanceTasks_UpdateStatus(TicEquipmentMaintenanceChangeStatus obj);
        TicEquipmentMaintenanceReportByIdCE TicEquipmentMaintenance_GetReportByID(int EmdID);
        List<TicEquipmentMaintenanceReprogramByIdCE> TicEquipmentMaintenance_GetReprogramByID(int EmdID);
        TicEquipmentMaintenanceDetailReportCE TicEquipmentMaintenanceDetail_Report(int EmdID);
    }
}
