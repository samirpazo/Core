using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.ServiceInterface
{
    public partial interface IExternalTradeService
    {
        DataTableAdapter ExtLiquidationExpense_P(DataTableRequest dt);

        ExtLiquidationExpense ExtLiquidationExpense_Save(ExtLiquidationExpense obj);
    }
}
