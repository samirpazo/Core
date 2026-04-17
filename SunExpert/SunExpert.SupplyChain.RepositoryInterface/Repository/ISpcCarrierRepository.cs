using SunExpert.Helper.Plugin;
using SunExpert.SupplyChain.Domain.Entity;
using SunExpert.SupplyChain.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.SupplyChain.RepositoryInterface.Repository
{
    public partial interface ISupplyChainRepository
    {
        DataTableAdapter SpcCarrier_P(DataTableRequest dtr);
        List<SpcCarrierCE> SpcCarrier_L(SpcCarrierFilter obj);
    }
}
