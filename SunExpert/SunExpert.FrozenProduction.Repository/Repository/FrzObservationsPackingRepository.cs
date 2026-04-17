using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzObservationsPacking_P(DataTableRequest dt)
        {
            return _DbContext.FrzObservationsPacking_P(dt);
        }
        public List<FrzObservationsPackingCE> FrzObservationsPacking_List(FrzObservationsPacking dt)
        {
            return _DbContext.FrzObservationsPacking_List(dt);
        }
    }
}
