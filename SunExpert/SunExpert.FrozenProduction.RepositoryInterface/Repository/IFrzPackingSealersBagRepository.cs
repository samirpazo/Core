using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzPackingSealersBag_P(DataTableRequest dt);
        List<FrzPackingSealersBagCE> FrzPackingSealersBag_L(FrzPackingSealersBag fas);
    }
}
