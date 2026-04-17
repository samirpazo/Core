using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain.Customize;
using SunExpert.SupplyChain.Domain.Entity;
using SunExpert.SupplyChain.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.SupplyChain.Repository
{
    public partial class SupplyChainRepository
    {
        public DataTableAdapter SpcTrafficViolation_P(DataTableRequest dtr)
        {
            return _DbContext.SpcTrafficViolation_P(dtr);
        }

        public List<SpcCarrierCE> SpcTrafficViolationCarrier_L()
        {
            return _DbContext.SpcTrafficViolationCarrier_L();
        }

        public List<MngDriverVehicleCarrierCE> SpcTrafficViolationVehicle_L(SpcTrafficViolationFilter filter)
        {
            return _DbContext.SpcTrafficViolationVehicle_L(filter);
        }
    }
}
