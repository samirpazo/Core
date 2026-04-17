using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {

        #region Verificar si tiene permiso para equipo
        IteEquipmentAssignmentCE IteEquipmentAssignment_EquipmentVerification(IteEquipmentAssignmentCE obj);
        #endregion

        #region Paginacion
        DataTableAdapter IteEquipmentAssignment_P(DataTableRequest obj);
        #endregion

        void IteEquipmentAssignment_AssignQr(int teaID);
    }
}
