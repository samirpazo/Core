using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        List<PrfSupplyingCE> PrfSupplying_L();


        #region Supplying - Listar Parihuelas pendientes por abastecer
        List<PrfSupplyingEarringCE> PrfSupplyingEarring_L(PrfSupplyingFilter obj);
        #endregion

        List<PrfSupplyingEarringCE> PrfSupplyingEarringDetail_L(PrfSupplyingFilter obj);
    }
}
