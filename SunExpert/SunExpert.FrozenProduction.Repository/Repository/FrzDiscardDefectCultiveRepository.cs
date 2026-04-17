using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {

        public DataTableAdapter FrzDiscardDefectCultive_P(DataTableRequest dt)
        {
            return _DbContext.FrzDiscardDefectCultive_P(dt);
        }


        public List<FrzDiscardDefectCultiveCE> FrzDiscardDefectCultive_L(FrzDiscardDefectCultiveCE obj)
        {
            return _DbContext.FrzDiscardDefectCultive_L(obj);
        }

    }
}
