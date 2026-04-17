using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        #region - reporte de lotes rechazados por maduros
        List<PrfLotRejectedByMatureCE> PrfLotRejectedByMature_R(PrfLotRejectedByMatureFilter obj);
        #endregion

    }
}
