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
        DataTableAdapter TicEquipmentLicense_P(DataTableRequest obj);
        #endregion

        #region Guardar
        TicEquipmentLicense TicEquipmentLicense_Save(TicEquipmentLicense obj);
        #endregion
        #region Licencias disponibles
        List<TicLicenceAvailableCE> TicLicenceAvailableCE(TicEquipmentLicenseFilter flt);
        #endregion

        #region Listar Historial Asignaciones Licencia
        List<TicLicenseHistoryCE> TicLicenseHistoryCE_L(TicEquipmentLicenseFilter flt);
        #endregion

        #region SaveHistoryLicense -> Actualiza o Agrega Licencia al Historial
        TicLicenseHistory SaveHistoryLicense(TicLicenseHistory obj);
        #endregion
    }
}
