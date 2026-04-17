using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzExportPalletCustomerCE> FrzExportPalletCustomer_L()
        {
            return _DbContext.FrzExportPalletCustomer_L();
        }

        public List<FrzExportPalletCustomerNumberOrderCE> FrzExportPalletCustomer_SearchNumberOrder(string UwoCustomerID)
        {
            return _DbContext.FrzExportPalletCustomer_SearchNumberOrder(UwoCustomerID);
        }
    }
}
