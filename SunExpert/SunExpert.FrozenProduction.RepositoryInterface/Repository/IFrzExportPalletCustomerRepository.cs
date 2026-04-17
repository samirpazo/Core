using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzExportPalletCustomerCE> FrzExportPalletCustomer_L();

        List<FrzExportPalletCustomerNumberOrderCE> FrzExportPalletCustomer_SearchNumberOrder(string UwoCustomerID);


    }
}
