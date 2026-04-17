using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    //class PrfCreatePalletTempMirrorRepository
    public partial class FreshProductionRepository
    {
        public List<PrfCreatePalletTempMirrorListCE> PrfCreatePalletTempMirrorList(PrfCreatePalletTempMirrorListCE obj)
        {
            return _DbContext.PrfCreatePalletTempMirrorList(obj);
        }
    }
}
