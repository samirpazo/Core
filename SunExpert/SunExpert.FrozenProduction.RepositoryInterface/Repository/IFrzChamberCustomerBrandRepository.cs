using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzChamberCustomerBrand_P(DataTableRequest dt);

        List<FrzChamberCustomerBrandCE> FrzChamberCustomerBrand_L(FrzChamberCustomerBrandCE obj);
        List<FrzChamberCustomerBrandCE> ListClientBrans(int cumID, string Search);
    }
}
