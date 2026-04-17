using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Entity;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        PrfSampleQualityDamageDetail PrfSampleQualityDamageDetail_Save(PrfSampleQualityDamageDetail obj);

        List<PrfSampleQualityDamageCE> PrfSampleQualityDamageDetail_SumGroup(int RcfID);
    }
}
