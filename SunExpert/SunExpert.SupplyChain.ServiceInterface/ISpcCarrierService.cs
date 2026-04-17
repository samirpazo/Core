using SunExpert.Helper.Plugin;
using SunExpert.SupplyChain.Domain;
using SunExpert.SupplyChain.Domain.Entity;
using SunExpert.SupplyChain.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.SupplyChain.ServiceInterface
{
    public partial interface ISupplyChainService
    {
        DataTableAdapter SpcCarrier_P(DataTableRequest dtr);

        SpcCarrier SpcCarrier_S(SpcCarrier obj);

        List<SpcCarrierCE> SpcCarrier_L(SpcCarrierFilter obj);
    }
}
