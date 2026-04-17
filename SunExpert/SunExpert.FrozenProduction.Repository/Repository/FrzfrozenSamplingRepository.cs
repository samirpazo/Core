using System.Data;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzfrozenSampling_P(DataTableRequest obj)
        {
            return _DbContext.FrzfrozenSampling_P(obj);
        }

        public FrzfrozenSamplingCE FrzfrozenSampling_S(FrzfrozenSamplingCE obj)
        {
            return _DbContext.FrzfrozenSampling_S(obj);
        }

        public DataTable PrfReport_sampling_RPdf(FrzfrozenSamplingCE obj)
        {
            return _DbContext.PrfReport_sampling_RPdf(obj);
        }
        public FrzfrozenSamplingCE samplingSearch_LlpID(FrzfrozenSamplingCE obj)
        {
            return _DbContext.samplingSearch_LlpID(obj);
        }

    }
}
