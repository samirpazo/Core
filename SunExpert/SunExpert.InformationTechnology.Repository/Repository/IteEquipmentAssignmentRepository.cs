using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {

        #region Verificar si tiene permiso para equipo
        public IteEquipmentAssignmentCE IteEquipmentAssignment_EquipmentVerification(IteEquipmentAssignmentCE obj)
        {
            return _DbContext.IteEquipmentAssignment_EquipmentVerification(obj);
        }
        #endregion


        #region Paginación
        public DataTableAdapter IteEquipmentAssignment_P(DataTableRequest obj)
        {
            return _DbContext.IteEquipmentAssignment_P(obj);
        }
        #endregion

        public void IteEquipmentAssignment_AssignQr(int teaID)
        {
            _DbContext.IteEquipmentAssignment_AssignQr(teaID);
        }
    }
}
