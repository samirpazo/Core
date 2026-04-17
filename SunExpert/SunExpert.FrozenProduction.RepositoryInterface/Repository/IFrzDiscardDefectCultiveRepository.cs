using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzDiscardDefectCultive_P(DataTableRequest dt);

        List<FrzDiscardDefectCultiveCE> FrzDiscardDefectCultive_L(FrzDiscardDefectCultiveCE obj);

    }
}
