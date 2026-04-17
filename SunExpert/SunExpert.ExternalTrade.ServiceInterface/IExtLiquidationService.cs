using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.ServiceInterface
{
    public partial interface IExternalTradeService
    {
        DataTableAdapter ExtLiquidation_P(DataTableRequest dt);

        ExtLiquidation ExtLiquidation_Save(ExtLiquidation obj);
    }
}
