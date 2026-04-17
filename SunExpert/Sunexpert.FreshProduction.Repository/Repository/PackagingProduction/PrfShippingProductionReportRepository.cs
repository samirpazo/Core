using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        #region - reporte de produccion de linea de empaque
        public List<PrfShippingProductionReportCE> PrfShippingLineProductionReport_L(PrfShippingProductionReportCE obj)
        {
            return _DbContext.PrfShippingLineProductionReport_L(obj);
        }
        #endregion
    }
}
