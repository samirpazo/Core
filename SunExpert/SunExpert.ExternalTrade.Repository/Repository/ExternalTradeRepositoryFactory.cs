
using SunExpert.ExternalTrade.RepositoryInterface.Repository;
using SunExpert.Framework.DataContextInterface;

namespace SunExpert.ExternalTrade.Repository
{
    public static class ExternalTradeRepositoryFactory
    {
        public static IExternalTradeRepository ExternalTradeRepository(IContextDbContext db)
        {
            return new ExternalTradeRepository(db);
        }
    }
}
