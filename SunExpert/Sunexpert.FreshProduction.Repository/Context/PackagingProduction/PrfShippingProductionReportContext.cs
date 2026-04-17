using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        #region - reporte de produccion linea de empaque
        public List<PrfShippingProductionReportCE> PrfShippingLineProductionReport_L(PrfShippingProductionReportCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfShippingLineProductionReport_L",
                    SqlHelper.SqlParameter("DateBegin", obj.DateBegin),
                    SqlHelper.SqlParameter("DateEnd", obj.DateEnd),
                    SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)

                );

            return ObjContext.Translate<PrfShippingProductionReportCE>(reader).ToList();
        }
        #endregion
    }
}
