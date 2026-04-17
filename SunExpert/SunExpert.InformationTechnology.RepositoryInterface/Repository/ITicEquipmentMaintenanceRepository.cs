using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {
        DataTableAdapter TicEquipmentMaintenance_P(DataTableRequest obj);
        DataTableAdapter TicEquipmentMaintenanceDetail_P(DataTableRequest dt);
        List<TicEquipmentMaintenanceListCE> TicEquipmentMaintenance_L(TicEquipmentMaintenanceListFilter obj);
        List<TicEquipmentMaintenanceByIdCE> TicEquipmentMaintenance_GetMaintenanceByID(int TemID);
        bool TicEquipmentMaintenance_D(int TemID);
        List<TicEquipmentMaintenanceGroupDetailCE> TicEquipmentMaintenanceGroup_Detail(int EmgID);
        List<TicEquipmentMaintenanceDetailReprograListCE> TicEquipmentMaintenanceDetailReprogram_List(int EmgID);
    }
}
