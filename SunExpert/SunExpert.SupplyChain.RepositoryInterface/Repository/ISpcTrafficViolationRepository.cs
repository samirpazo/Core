using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain.Customize;
using SunExpert.SupplyChain.Domain.Entity;
using SunExpert.SupplyChain.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.SupplyChain.RepositoryInterface.Repository
{
    public partial interface ISupplyChainRepository
    {
        DataTableAdapter SpcTrafficViolation_P(DataTableRequest dtr);
        List<SpcCarrierCE> SpcTrafficViolationCarrier_L();
        List<MngDriverVehicleCarrierCE> SpcTrafficViolationVehicle_L(SpcTrafficViolationFilter filter);
    }
}
