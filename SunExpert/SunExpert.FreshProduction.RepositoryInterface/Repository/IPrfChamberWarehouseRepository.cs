using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        DataTableAdapter PrfChamberWarehouse_P(DataTableRequest dtr);
        List<PrfChamberWarehouseCE> PrfChamberWarehouse_ByPltCorrelative(int PltCorrelative, int TypeDestiny);
        PrfCoolingChamber PrfChamberWarehouse_S(PrfCoolingChamber obj);
    }
}
