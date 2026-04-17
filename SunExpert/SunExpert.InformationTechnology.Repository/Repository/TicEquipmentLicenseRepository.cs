using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {

        #region Paginacion
        public DataTableAdapter TicEquipmentLicense_P(DataTableRequest dt)
        {
            return _DbContext.TicEquipmentLicense_P(dt);
        }
        #endregion

        #region Licencias Disponibles
        public List<TicLicenceAvailableCE> TicLicenceAvailableCE(TicEquipmentLicenseFilter flt)
        {
            return _DbContext.TicLicenceAvailableCE(flt);
        }
        #endregion

        #region Listar Historial Asignaciones Licencia
        public List<TicLicenseHistoryCE> TicLicenseHistoryCE_L(TicEquipmentLicenseFilter flt)
        {
            return _DbContext.TicLicenseHistoryCE_L(flt);
        }
        #endregion
    }
}
