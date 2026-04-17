using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        #region - reporte de abastecimiento de fruta
        List<PrfSupplingFruitCE> PrfSupplingFruit_R(PrfSupplingFruitFilter obj);
        #endregion

    }
}
