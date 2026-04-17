using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain.Customize;
using SunExpert.SupplyChain.Domain;
using SunExpert.SupplyChain.Domain.Entity;
using SunExpert.SupplyChain.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.SupplyChain.ServiceInterface
{
    public partial interface ISupplyChainService
    {
        DataTableAdapter SpcTrafficViolation_P(DataTableRequest dtr);
        SpcTrafficViolation SpcTrafficViolation_S(SpcTrafficViolation obj);
        List<SpcCarrierCE> SpcTrafficViolationCarrier_L();
        List<MngDriverVehicleCarrierCE> SpcTrafficViolationVehicle_L(SpcTrafficViolationFilter filter);
    }
}
