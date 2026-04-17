using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzCustomersMaturation_P(DataTableRequest dt);

        List<FrzCustomersMaturationCE> FrzCustomersMaturation_L(FrzCustomersMaturationCE obj);
        List<FrzCustomersMaturationCE> ListClientMaturation(int SpvId, string Search);
    }
}
