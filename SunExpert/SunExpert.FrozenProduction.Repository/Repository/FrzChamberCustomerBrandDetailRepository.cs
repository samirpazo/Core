using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzChamberCustomerBrandDetailCE> FrzChamberCustomerBrandDetail_P(FrzChamberCustomerBrandDetailCE obj)
        {
            return _DbContext.FrzChamberCustomerBrandDetail_P(obj);
        }
    }
}
