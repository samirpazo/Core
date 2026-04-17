using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzColorByCultive_P(DataTableRequest dt);
        List<FrzColorByCultiveCE> FrzColorByCultive_L(FrzColorByCultiveCE obj);

    }
}
