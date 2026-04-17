using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.ServiceInterface
{
    public partial interface IExternalTradeService
    {
        ExtShipmentNotifier ExtShipmentNotifier_Save(ExtShipmentNotifier obj);
    }
}
