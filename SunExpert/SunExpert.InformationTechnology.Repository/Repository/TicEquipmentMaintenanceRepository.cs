using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;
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
        public DataTableAdapter TicEquipmentMaintenance_P(DataTableRequest dt)
        {
            return _DbContext.TicEquipmentMaintenance_P(dt);
        }

        public DataTableAdapter TicEquipmentMaintenanceDetail_P(DataTableRequest dt)
        {
            return _DbContext.TicEquipmentMaintenanceDetail_P(dt);
        }

        public List<TicEquipmentMaintenanceListCE> TicEquipmentMaintenance_L(TicEquipmentMaintenanceListFilter obj)
        {
            return _DbContext.TicEquipmentMaintenance_L(obj);
        }
        public List<TicEquipmentMaintenanceByIdCE> TicEquipmentMaintenance_GetMaintenanceByID(int TemID)
        {
            return _DbContext.TicEquipmentMaintenance_GetMaintenanceByID(TemID);
        }
        public bool TicEquipmentMaintenance_D(int TemID)
        {
            return _DbContext.TicEquipmentMaintenance_D(TemID);
        }

        public List<TicEquipmentMaintenanceGroupDetailCE> TicEquipmentMaintenanceGroup_Detail(int EmgID)
        {
            return _DbContext.TicEquipmentMaintenanceGroup_Detail(EmgID);
        }

        public List<TicEquipmentMaintenanceDetailReprograListCE> TicEquipmentMaintenanceDetailReprogram_List(int EmgID)
        {
            return _DbContext.TicEquipmentMaintenanceDetailReprogram_List(EmgID);
        }
        

    }
}
