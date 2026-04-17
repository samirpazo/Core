using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {

        #region Paginacion
        DataTableAdapter TicEquipmentAccessory_P(DataTableRequest obj);
        #endregion

        #region Lista Solo Accesorios Disponibles para asignar
        List<TicEquipmentAccessoryCE> TicEquipmentAccessory_L(TicEquipmentAccessoryFilter flt);
        #endregion

        #region Guardar
        TicEquipmentAccessory TicEquipmentAccessory_Save(TicEquipmentAccessory obj);
        #endregion

        #region Historial
        List<TicAccessoryAssignmentHistoryCE> TicEquipmentAccessory_H(TicEquipmentAccessoryFilter flt);
        #endregion

        #region SaveHistoryLicense -> Actualiza o Agrega Licencia al Historial
       bool SaveListHistoryAccessory(List<TicAccessoryAssignmentHistory> list);
        #endregion
    }
}
