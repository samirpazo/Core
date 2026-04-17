using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {

        #region Paginacion
        DataTableAdapter TicEquipmentAssignament_P(DataTableRequest obj);
        #endregion


        #region Guardar
        TicEquipmentAssignament TicEquipmentAssignament_Save(TicEquipmentAssignament obj);
        #endregion


        #region Buscar por persona
        TicEquipmentAssignamentCE TicEquipmentAssignament_Search(TicEquipmentAssignamentFilter obj);
        #endregion


        #region Para reporte de cargo
        DataTable TicEquipmentAsisgnament_DeliveryCharge(TicEquipmentAssignamentFilter fil);
        #endregion


        #region Para detalle de reporte de cargo
        List<TicEquipmentAssignamentDetailCE> TicEquipmentAsisgnamentDetail_DeliveryCharge(TicEquipmentAssignamentDetailFilter fil);
        #endregion

    }
}
