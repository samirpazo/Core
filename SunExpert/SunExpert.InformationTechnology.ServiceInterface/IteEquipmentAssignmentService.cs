using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {

        #region Verificar si tiene permiso para equipo
        IteEquipmentAssignmentCE IteEquipmentAssignment_EquipmentVerification(IteEquipmentAssignmentCE obj);
        #endregion

        #region Paginacion
        DataTableAdapter IteEquipmentAssignment_P(DataTableRequest obj);
        #endregion

        #region Verificar si tiene permiso para equipo
        IteEquipmentAssignment IteEquipmentAssignment_Save(IteEquipmentAssignment obj);
        #endregion


        #region Asignar el pegado del Qr
        void IteEquipmentAssignment_AssignQr(int teaID);
        #endregion
    }
}
