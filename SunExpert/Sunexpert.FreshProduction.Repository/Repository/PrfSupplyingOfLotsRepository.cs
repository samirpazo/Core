using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter SupplyingOfLots_P(DataTableRequest dt)
        {
            return _DbContext.SupplyingOfLots_P(dt);
        }

        public void SupplyingOfLots_Save(int SppID, int requestID)
        {
            _DbContext.SupplyingOfLots_Save(SppID, requestID);
        }
    }
}
