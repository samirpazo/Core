using System.Collections.Generic;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {

        #region Save
        TicEquipmentAssignamentDetail TicEquipmentAssignamentDetail_Save(TicEquipmentAssignamentDetail obj);
        #endregion

        #region Listar y buscar detalles
        List<TicEquipmentAssignamentDetailCE> TicEquipmentAssignamentDetail_L(TicEquipmentAssignamentDetailFilter fil);
        #endregion

    }
}
