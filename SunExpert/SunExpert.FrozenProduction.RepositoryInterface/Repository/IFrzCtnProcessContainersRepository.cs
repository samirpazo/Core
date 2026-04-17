using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzCtnProcessContainers_P(DataTableRequest dt);

        List<FrzCtnProcessContainersCE> FrzCtnProcessContainers_L(FrzCtnProcessContainers obj);

        FrzCtnProcessEntryContainers FrzCtnProcessContainers_Savecarcontainer(FrzCtnProcessEntryContainers obj);

        List<FrzCtnProcessContainersCarCE> FrzCtnProcessContainers_L(int FpcID);

        FrzCtnProcessContainersCarCE FrzCtnProcessContainersCar_Transfers(FrzCtnProcessContainersCarCE obj);

    }
}
