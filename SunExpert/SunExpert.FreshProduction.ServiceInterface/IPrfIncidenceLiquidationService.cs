using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        PrfIncidenceLiquidation PrfIncidenceLiquidation_Save(PrfIncidenceLiquidation obj);
        DataTableAdapter PrfIncidenceLiquidation_P(DataTableRequest dr);
        List<PrfLiquidationOV> Liquidation_List();

    }
}
