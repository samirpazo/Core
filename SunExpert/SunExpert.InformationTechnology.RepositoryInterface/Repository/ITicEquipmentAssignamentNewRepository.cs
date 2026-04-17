using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {
        #region Paginacion
        DataTableAdapter TicEquipmentAssignamentNew_P(DataTableRequest dt);
        #endregion

        #region Listar y buscar
        TicEquipmentAssignamentNewCE TicEquipmentAssignamentNew_L(int EanID, int Devolution);
        List<TicEquipmentDetailDevolutionCE> TicEquipmentAssignamentNew_LD(int EanID);
        #endregion

        DataTable TicEquipmentAssignamentNew_Excel(DataTableRequest obj);

        List<TicEquipmentAssignamentNewCE> TicAssignamentWithUsersExpired_L(TicEquipmentAssignamentNewFilter flt);

    }
}
