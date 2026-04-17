using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {
        DataTableAdapter TicEquipmentAssignamentNew_P(DataTableRequest obj);
        TicEquipmentAssignamentNew TicEquipmentAssignamentNew_Save(TicEquipmentAssignamentNew obj);
        TicDevolution TicDevolution_SaveDevolution(TicDevolution obj);
        TicEquipmentAssignamentNewCE TicEquipmentAssignamentNew_L(int EanID, int Devolution);
        List<TicEquipmentDetailDevolutionCE> TicEquipmentAssignamentNew_LD(int EanID);
        DataTable TicEquipmentAssignamentNew_Excel(DataTableRequest obj);
        List<TicEquipmentAssignamentNewCE> TicAssignamentWithUsersExpired_L(TicEquipmentAssignamentNewFilter flt);
    }
}
