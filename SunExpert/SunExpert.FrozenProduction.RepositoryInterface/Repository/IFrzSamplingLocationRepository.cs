using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzSamplingLocation_P(DataTableRequest dt);

        List<FrzSamplingLocationCE> FrzSamplingLocation_L(FrzSamplingLocationCE obj);
    }
}
