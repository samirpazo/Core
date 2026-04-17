using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public List<PrfSampleQualityDamageCE> PrfSampleQualityDamageDetail_SumGroup(int RcfID)
        {
            return _DbContext.PrfSampleQualityDamageDetail_SumGroup(RcfID);
        }
    }
}
