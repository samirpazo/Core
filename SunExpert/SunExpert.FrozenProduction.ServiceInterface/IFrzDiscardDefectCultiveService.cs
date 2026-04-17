using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        FrzDiscardDefectCultive FrzDiscardDefectCultive_Save(FrzDiscardDefectCultive obj);

        DataTableAdapter FrzDiscardDefectCultive_P(DataTableRequest dr);

        List<FrzDiscardDefectCultiveCE> FrzDiscardDefectCultive_L(FrzDiscardDefectCultiveCE obj);

    }
}
