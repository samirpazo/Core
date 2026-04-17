using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    //internal class FrzProcessSamplingRepository
    public partial class FrozenProductionRepository
    {

        public List<FrzProcessSamplingCE> FrzCtnLinesProcessSampling_L(FrzProcessSamplingCE obj)
        {
            return _DbContext.FrzCtnLinesProcessSampling_L(obj);
        }
        public DataTableAdapter FrzCtnProcessSampling_P(DataTableRequest dt)
        {
            return _DbContext.FrzCtnProcessSampling_P(dt);
        }

        /* public FrzProcessSamplingCE FrzProcessSamplingById_S(FrzProcessSamplingCE filter)
         {
             return _DbContext.FrzProcessSamplingById_S(filter);
         }*/

        public List<FrzProcessSamplingCE> FrzCtnLinesProcessSampling_List(FrzProcessSamplingCE obj)
        {
            return _DbContext.FrzCtnLinesProcessSampling_List(obj);
        }

        public List<FrzProcessSamplingDetailCE> FrzProcessSamplingDetail_L_ByID(FrzProcessSamplingDetailCE obj)
        {
            return _DbContext.FrzProcessSamplingDetail_L_ByID(obj);
        }

        public List<FrzCtnLinesProcessCE> FrzCtnProcessSampling_ListPeriod(FrzProcessSamplingCE obj)
        {
            return _DbContext.FrzCtnProcessSampling_ListPeriod(obj);
        }
    }
}
