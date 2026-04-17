using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        #region - reporte de abastecimiento de fruta
        public List<PrfSupplingFruitCE> PrfSupplingFruit_R(PrfSupplingFruitFilter obj)
        {
            return _DbContext.PrfSupplingFruit_R(obj);
        }
        #endregion

    }
}
