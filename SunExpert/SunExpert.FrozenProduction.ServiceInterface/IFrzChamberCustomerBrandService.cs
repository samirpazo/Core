using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzChamberCustomerBrand FrzChamberCustomerBrand_Save(FrzChamberCustomerBrand obj);

        DataTableAdapter FrzChamberCustomerBrand_P(DataTableRequest dr);

        List<FrzChamberCustomerBrandCE> FrzChamberCustomerBrand_L(FrzChamberCustomerBrandCE obj);

        List<FrzChamberCustomerBrandCE> ListClientBrans(int cumID, string Search);
    }
}
