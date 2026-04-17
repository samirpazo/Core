using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {
        #region Paginacion
        DataTableAdapter TicEquipmentLicense_P(DataTableRequest dt);
        #endregion

        #region Licencias Disponibles
        List<TicLicenceAvailableCE> TicLicenceAvailableCE(TicEquipmentLicenseFilter flt);
        #endregion

        #region Listar Historial Asignaciones Licencia
        List<TicLicenseHistoryCE> TicLicenseHistoryCE_L(TicEquipmentLicenseFilter flt);
        #endregion

    }
}
