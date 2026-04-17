using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        List<PrfSupplyingCE> PrfSupplying_L();

        #region Supplying - Listar Parihuelas pendientes por abastecer
        List<PrfSupplyingEarringCE> PrfSupplyingEarring_L(PrfSupplyingFilter obj);
        #endregion

        #region Supplying Detail - Save
        PrfSupplyingDetail PrfSupplying_Save(PrfSupplyingDetail obj);
        #endregion

        List<PrfSupplyingEarringCE> PrfSupplyingEarringDetail_L(PrfSupplyingFilter obj);
    }
}
