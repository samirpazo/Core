using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.RepositoryInterface.Repository
{
    public partial interface IExternalTradeRepository
    {
        DataTableAdapter ExtLiquidationExpense_P(DataTableRequest dt);
    }
}
