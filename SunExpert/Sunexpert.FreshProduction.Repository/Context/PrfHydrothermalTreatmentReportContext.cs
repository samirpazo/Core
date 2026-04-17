using System.Collections.Generic;
using System.Data;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        #region reporte de tratamiento de hidrotermino
        public List<PrfHydrothermalTreatmentReportCE> PrfHydrothermalTreatmentReport_R(PrfHydrothermalTreatmentReportFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfHydrothermalTreatmentReport_R",
                    SqlHelper.SqlParameter("DateBegin", obj.DateBegin),
                    SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                );

            return ObjContext.Translate<PrfHydrothermalTreatmentReportCE>(reader).ToList();
        }
        #endregion

        #region reporte de tratamiento hidrotermico
        public DataTable PrfHydrothermalTreatmentReportPdf_R(PrfHydrothermalTreatmentReportFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfHydrothermalTreatmentReport_R",
                    SqlHelper.SqlParameter("DateBegin", obj.DateBegin),
                    SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        #endregion

    }
}
