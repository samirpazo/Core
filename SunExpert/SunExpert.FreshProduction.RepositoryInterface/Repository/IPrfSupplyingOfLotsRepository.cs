using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        DataTableAdapter SupplyingOfLots_P(DataTableRequest dt);
        void SupplyingOfLots_Save(int SppID, int requestID);
    }
}
