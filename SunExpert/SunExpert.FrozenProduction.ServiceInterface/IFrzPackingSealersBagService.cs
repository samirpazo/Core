using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzPackingSealersBag_P(DataTableRequest dr);

        FrzPackingSealersBag FrzPackingSealersBag_Save(FrzPackingSealersBag fas);

        List<FrzPackingSealersBagCE> FrzPackingSealersBag_L(FrzPackingSealersBag fas);
    }
}
