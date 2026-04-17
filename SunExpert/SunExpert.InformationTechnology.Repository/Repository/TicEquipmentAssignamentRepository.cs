using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {

        #region Paginacion
        public DataTableAdapter TicEquipmentAssignament_P(DataTableRequest dt)
        {
            return _DbContext.TicEquipmentAssignament_P(dt);

        }
        #endregion

        #region buscar por trabajador
        public TicEquipmentAssignamentCE TicEquipmentAssignament_Search(TicEquipmentAssignamentFilter dt)
        {
            return _DbContext.TicEquipmentAssignament_Search(dt);
        }

        #endregion

        #region Para reporte de cargo
        public DataTable TicEquipmentAsisgnament_DeliveryCharge(TicEquipmentAssignamentFilter fil)
        {
            return _DbContext.TicEquipmentAsisgnament_DeliveryCharge(fil);
        }
        #endregion

        #region Para detalle de reporte de cargo
        public List<TicEquipmentAssignamentDetailCE> TicEquipmentAsisgnamentDetail_DeliveryCharge(TicEquipmentAssignamentDetailFilter fil)
        {
            return _DbContext.TicEquipmentAsisgnamentDetail_DeliveryCharge(fil);
        }
        #endregion
    }
}
