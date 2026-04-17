using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        #region - reporte de lotes rechazados por maduros
        List<PrfLotRejectedByMatureCE> PrfLotRejectedByMature_R(PrfLotRejectedByMatureFilter obj);
        #endregion

    }
}
