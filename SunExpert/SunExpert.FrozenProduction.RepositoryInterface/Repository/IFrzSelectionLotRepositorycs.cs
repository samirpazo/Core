using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzSelectionLot_P(DataTableRequest dt);

        PrfCompanyCE PrfCompany_GetCompany();


    }
}
