using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzCtnProcessContainers_P(DataTableRequest dt)
        {
            return _DbContext.FrzCtnProcessContainers_P(dt);
        }

        public List<FrzCtnProcessContainersCE> FrzCtnProcessContainers_L(FrzCtnProcessContainers obj)
        {
            return _DbContext.FrzCtnProcessContainers_L(obj);
        }

        public FrzCtnProcessEntryContainers FrzCtnProcessContainers_Savecarcontainer(FrzCtnProcessEntryContainers obj)
        {
            return _DbContext.FrzCtnProcessContainers_Savecarcontainer(obj);
        }

        public List<FrzCtnProcessContainersCarCE> FrzCtnProcessContainers_L(int FpcID)
        {
            return _DbContext.FrzCtnProcessContainers_L(FpcID);
        }
        public FrzCtnProcessContainersCarCE FrzCtnProcessContainersCar_Transfers(FrzCtnProcessContainersCarCE obj)
        {
            return _DbContext.FrzCtnProcessContainersCar_Transfers(obj);
        }


    }
}
