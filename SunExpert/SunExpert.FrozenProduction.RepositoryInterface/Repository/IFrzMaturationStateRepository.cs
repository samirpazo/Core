using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {


        DataTableAdapter FrzMaturationState_P(DataTableRequest dt);

    }
}
