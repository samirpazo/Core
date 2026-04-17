using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        #region - reporte de lotes rechazados por maduros
        public List<PrfLotRejectedByMatureCE> PrfLotRejectedByMature_R(PrfLotRejectedByMatureFilter obj)
        {
            return _DbContext.PrfLotRejectedByMature_R(obj);
        }
        #endregion

    }
}
