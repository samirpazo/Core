using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.RepositoryInterface.Repository
{
    public partial interface IExternalTradeRepository
    {
        DataTableAdapter ExtCustomerContact_P(DataTableRequest dtr);
    }
}
