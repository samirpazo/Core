using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        #region - reporte de abastecimiento de fruta
        List<PrfSupplingFruitCE> PrfSupplingFruit_R(PrfSupplingFruitFilter obj);
        #endregion

    }
}
