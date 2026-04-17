using SunExpert.Helper.Plugin;
using SunExpert.SupplyChain.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.SupplyChain.ServiceInterface
{
    public partial interface ISupplyChainService
    {
        DataTableAdapter SpcDocument_P(DataTableRequest dtr);

        SpcDocument SpcDocument_S(SpcDocument obj);

        List<SpcDocument> SpcDocument_L(int SpcID);

    }
}
