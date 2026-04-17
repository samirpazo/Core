using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzColorByCultive FrzColorByCultive_Save(FrzColorByCultive obj);

        DataTableAdapter FrzColorByCultive_P(DataTableRequest dr);
        List<FrzColorByCultiveCE> FrzColorByCultive_L(FrzColorByCultiveCE obj);
    }
}
