using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrfTurnStop_P(DataTableRequest dt);
        PrfTurnStop PrfTurnStop_Save(PrfTurnStop dt);
    }
}
