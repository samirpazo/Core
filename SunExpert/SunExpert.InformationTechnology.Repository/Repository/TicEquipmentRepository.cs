using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {

        #region Paginacion
        public DataTableAdapter TicEquipment_P(DataTableRequest dt)
        {
            return _DbContext.TicEquipment_P(dt);
        }
        #endregion

        #region Listar y buscar
        public List<TicEquipmentCE> TicEquipment_L(TicEquipmentListFilter obj)
        {
            return _DbContext.TicEquipment_L(obj);
        }
        #endregion

        #region Historial Asignaciones Equipo
        public List<TicEquipmentHistoryCE> TicEquipment_H(int CgeID)
        {
            return _DbContext.TicEquipment_H(CgeID);
        }
        #endregion


        #region Dashboard Estadisticas
        public TicDashboardStatistics statistics()
        {
            return _DbContext.statistics();
        }
        #endregion

        #region Buscar solo por serie
        public List<TicEquipmentCE> TicEquipment_BySerie(TicEquipmentListFilter obj)
        {
            return _DbContext.TicEquipment_BySerie(obj);
        }
        #endregion

        #region Reporte Excel
        public DataTable TicEquipment_Excel(TicEquipmentFilter obj)
        {
            return _DbContext.TicEquipment_Excel(obj);
        }
        #endregion

        #region Detalle Alquiler
        public TicEquipmentRentalCE TicEquipmentRental_Detail(TicEquipmentAccessoryFilter obj)
        {
            return _DbContext.TicEquipmentRental_Detail(obj);
        }
        #endregion
    }
}
