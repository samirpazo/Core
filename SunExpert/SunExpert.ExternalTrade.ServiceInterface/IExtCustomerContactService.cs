using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.ServiceInterface
{
    public partial interface IExternalTradeService
    {
        ExtCustomerContact ExtCustomerContact_S(ExtCustomerContact obj);

        DataTableAdapter ExtCustomerContact_P(DataTableRequest dt);

    }
}
