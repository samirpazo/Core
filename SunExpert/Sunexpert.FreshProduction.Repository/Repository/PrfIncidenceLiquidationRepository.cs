using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;


namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public DataTableAdapter PrfIncidenceLiquidation_P(DataTableRequest obj)
        {
            return _DbContext.PrfIncidenceLiquidationByPagination(obj);
        }
        public List<PrfLiquidationOV> Liquidation_List()
        {
            return _DbContext.Liquidation_List();
        }


    }
}
