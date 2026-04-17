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
        DataTableAdapter TicEquipment_P(DataTableRequest dt);
        #endregion

        #region Listar y buscar
        List<TicEquipmentCE> TicEquipment_L(TicEquipmentListFilter obj);
        #endregion

        #region Historial Asignaciones Equipo
        List<TicEquipmentHistoryCE> TicEquipment_H(int CgeID);
        #endregion

        #region Dashboard Estadisticas
        TicDashboardStatistics statistics();
        #endregion

        #region Buscar solo por serie
        List<TicEquipmentCE> TicEquipment_BySerie(TicEquipmentListFilter obj);
        #endregion

        #region Reporte Excel
        DataTable TicEquipment_Excel(TicEquipmentFilter obj);
        #endregion

        TicEquipmentRentalCE TicEquipmentRental_Detail(TicEquipmentAccessoryFilter flt);
    }
}
