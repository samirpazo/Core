using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    //public interface IFrzProcessSamplingService
    public partial interface IFrozenProductionService
    {
        FrzProcessSampling FrzProcessSampling_Save(FrzProcessSampling obj);

        List<FrzProcessSamplingCE> FrzCtnLinesProcessSampling_L(FrzProcessSamplingCE obj);
        DataTableAdapter FrzCtnProcessSampling_P(DataTableRequest dr);

        /*FrzProcessSamplingCE FrzProcessSamplingById_S(FrzProcessSamplingCE filter);*/

        List<FrzProcessSamplingCE> FrzCtnLinesProcessSampling_List(FrzProcessSamplingCE obj);

        List<FrzProcessSamplingDetailCE> FrzProcessSamplingDetail_L_ByID(FrzProcessSamplingDetailCE obj);
        List<FrzCtnLinesProcessCE> FrzCtnProcessSampling_ListPeriod(FrzProcessSamplingCE obj);
    }
}
