using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;

namespace Sunexpert.FreshProduction.Repository
{
    //class PrfCreatePalletTemp Repository
    public partial class FreshProductionRepository
    {
        public List<PrfCreatePalletTempCE> PrfCreatePalletTemp_L(PrfCreatePalletTempFilter obj)
        {
            return _DbContext.PrfCreatePalletTemp_L(obj);
        }
    }
}
