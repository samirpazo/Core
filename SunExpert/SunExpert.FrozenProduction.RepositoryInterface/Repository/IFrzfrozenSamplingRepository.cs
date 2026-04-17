using System.Data;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzfrozenSampling_P(DataTableRequest dt);

        FrzfrozenSamplingCE FrzfrozenSampling_S(FrzfrozenSamplingCE obj);

        DataTable PrfReport_sampling_RPdf(FrzfrozenSamplingCE obj);

        FrzfrozenSamplingCE samplingSearch_LlpID(FrzfrozenSamplingCE obj);
    }
}
