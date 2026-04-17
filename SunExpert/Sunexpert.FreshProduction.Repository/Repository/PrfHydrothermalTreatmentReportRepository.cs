using System.Collections.Generic;
using System.Data;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        #region reporte de tratamiento de hidrotermino
        public List<PrfHydrothermalTreatmentReportCE> PrfHydrothermalTreatmentReport_R(PrfHydrothermalTreatmentReportFilter obj)
        {
            return _DbContext.PrfHydrothermalTreatmentReport_R(obj);
        }
        #endregion

        #region reporte de tratamiento hidrotermico
        public DataTable PrfHydrothermalTreatmentReportPdf_R(PrfHydrothermalTreatmentReportFilter obj)
        {
            return _DbContext.PrfHydrothermalTreatmentReportPdf_R(obj);
        }
        #endregion

    }
}
