using System.Collections.Generic;
using System.Data;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        #region reporte de tratamiento de hidrotermino
        List<PrfHydrothermalTreatmentReportCE> PrfHydrothermalTreatmentReport_R(PrfHydrothermalTreatmentReportFilter obj);
        #endregion

        #region reporte de tratamiento hidrotermico
        DataTable PrfHydrothermalTreatmentReportPdf_R(PrfHydrothermalTreatmentReportFilter obj);
        #endregion

    }
}
