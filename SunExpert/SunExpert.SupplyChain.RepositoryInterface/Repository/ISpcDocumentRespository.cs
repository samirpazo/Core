using SunExpert.Helper.Plugin;
using SunExpert.SupplyChain.Domain.Entity;
using System;
using System.Collections.Generic;

namespace SunExpert.SupplyChain.RepositoryInterface.Repository
{
    public partial interface ISupplyChainRepository
    {
        DataTableAdapter SpcDocument_P(DataTableRequest dtr);
        List<SpcDocument> SpcDocument_L(int SpcID);
    }
}
