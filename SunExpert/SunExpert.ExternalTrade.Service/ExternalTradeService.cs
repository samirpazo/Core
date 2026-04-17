using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.ExternalTrade.Repository;
using SunExpert.ExternalTrade.ServiceInterface;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService : IExternalTradeService
    {
        private IExternalTradeUoW GetUoWInstance()
        {
            return new ExternalTradeUow();
        }
    }
}
