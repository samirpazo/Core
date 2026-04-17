using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    //internal interface IFrzchamberdispatchtunnelsLevelService
    public partial interface IFrozenProductionService
    {
        FrzchamberdispatchtunnelsLevel FrzchamberdispatchtunnelsLevel_Save(FrzchamberdispatchtunnelsLevel obj);
        DataTableAdapter FrzchamberdispatchtunnelsLevel_P(DataTableRequest obj);

    }
}
