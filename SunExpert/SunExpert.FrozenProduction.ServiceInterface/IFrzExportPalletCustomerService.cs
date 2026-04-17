using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        List<FrzExportPalletCustomerCE> FrzExportPalletCustomer_L();

        List<FrzExportPalletCustomerNumberOrderCE> FrzExportPalletCustomer_SearchNumberOrder(string UwoCustomerID);


    }
}
