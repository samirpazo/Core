using System.Data;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzfrozenSampling_P(DataTableRequest dt);

        FrzfrozenSampling FrzfrozenSampling_Save(FrzfrozenSampling obj);
        FrzfrozenSamplingCE FrzfrozenSampling_S(FrzfrozenSamplingCE obj);

        DataTable PrfReport_sampling_RPdf(FrzfrozenSamplingCE obj);

        FrzfrozenSampling FrzfrozenSampling_Delete(FrzfrozenSampling obj);
        FrzfrozenSamplingCE samplingSearch_LlpID(FrzfrozenSamplingCE obj);
    }
}
