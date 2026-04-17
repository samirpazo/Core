using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    //public partial interface IFrzProductionGroupRepository
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzProductionGroup_P(DataTableRequest dt);
    }
}
