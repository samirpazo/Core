using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    //internal interface IFrzProcessSamplingRepository
    public partial interface IFrozenProductionRepository
    {
        List<FrzProcessSamplingCE> FrzCtnLinesProcessSampling_L(FrzProcessSamplingCE obj);

        /*List<FrzProcessSamplingCE> FrzCtnProcessSampling_P(FrzProcessSamplingCE obj);*/
        DataTableAdapter FrzCtnProcessSampling_P(DataTableRequest dt);

        /*FrzProcessSamplingCE FrzProcessSamplingById_S(FrzProcessSamplingCE filter);*/
        List<FrzProcessSamplingCE> FrzCtnLinesProcessSampling_List(FrzProcessSamplingCE obj);

        List<FrzProcessSamplingDetailCE> FrzProcessSamplingDetail_L_ByID(FrzProcessSamplingDetailCE obj);
        List<FrzCtnLinesProcessCE> FrzCtnProcessSampling_ListPeriod(FrzProcessSamplingCE obj);
    }
}
