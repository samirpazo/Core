using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzSamplingLocation_P(DataTableRequest obj)
        {
            return _DbContext.FrzSamplingLocation_P(obj);
        }


        public List<FrzSamplingLocationCE> FrzSamplingLocation_L(FrzSamplingLocationCE obj)
        {
            return _DbContext.FrzSamplingLocation_L(obj);
        }
    }
}
