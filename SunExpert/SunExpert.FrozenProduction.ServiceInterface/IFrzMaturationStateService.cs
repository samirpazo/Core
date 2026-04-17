using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        DataTableAdapter FrzMaturationState_P(DataTableRequest dr);

        FrzMaturationState FrzMaturationState_Save(FrzMaturationState obj);

    }
}
