using SunExpert.Helper.Plugin;
using SunExpert.SupplyChain.Domain;
using SunExpert.SupplyChain.Domain.Entity;
using SunExpert.SupplyChain.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.SupplyChain.Repository
{
    public partial class SupplyChainRepository
    {
        public DataTableAdapter SpcCarrier_P(DataTableRequest dtr)
        {
            return _DbContext.SpcCarrier_P(dtr);
        }

        public List<SpcCarrierCE> SpcCarrier_L(SpcCarrierFilter obj)
        {
            return _DbContext.SpcCarrier_L(obj);
        }

    }
}
