using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {
        public DataTableAdapter TicEquipmentMaintenanceTasks_P(DataTableRequest dt)
        {
            return _DbContext.TicEquipmentMaintenanceTasks_P(dt);
        }
        public bool TicEquipmentMaintenanceTasks_UpdateStatus(TicEquipmentMaintenanceChangeStatus obj)
        {
            return _DbContext.TicEquipmentMaintenanceTasks_UpdateStatus(obj);
        }
        public TicEquipmentMaintenanceReportByIdCE TicEquipmentMaintenance_GetReportByID(int EmdID)
        {
            return _DbContext.TicEquipmentMaintenance_GetReportByID(EmdID);
        }
        public List<TicEquipmentMaintenanceReprogramByIdCE> TicEquipmentMaintenance_GetReprogramByID(int EmdID)
        {
            return _DbContext.TicEquipmentMaintenance_GetReprogramByID(EmdID);
        }

        public TicEquipmentMaintenanceDetailReportCE TicEquipmentMaintenanceDetail_Report(int EmdID)
        {
            return _DbContext.TicEquipmentMaintenanceDetail_Report(EmdID);
        }


    }
}
