using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzCustomersMaturation FrzCustomersMaturation_Save(FrzCustomersMaturation obj);

        DataTableAdapter FrzCustomersMaturation_P(DataTableRequest dr);

        List<FrzCustomersMaturationCE> FrzCustomersMaturation_L(FrzCustomersMaturationCE obj);

        List<FrzCustomersMaturationCE> ListClientMaturation(int SpvId, string Search);
    }
}
