using SunExpert.Helper.Plugin;
using SunExpert.SupplyChain.Domain.Entity;
using System;
using System.Collections.Generic;

namespace SunExpert.SupplyChain.Repository
{
    public partial class SupplyChainRepository
    {
        public DataTableAdapter SpcDocument_P(DataTableRequest dtr)
        {
            return _DbContext.SpcDocument_P(dtr);
        }

        public List<SpcDocument> SpcDocument_L(int SpcID)
        {
            return _DbContext.SpcDocument_L(SpcID);
        }
    }
}
