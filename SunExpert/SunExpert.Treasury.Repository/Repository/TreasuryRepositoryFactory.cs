using Sunexpert.Treasury.RepositoryInterface.Repository;
using SunExpert.Framework.DataContextInterface;

namespace Sunexpert.Treasury.Repository
{
    public static class TreasuryRepositoryFactory
    {
        public static ITreasuryRepository TreasuryRepository(IContextDbContext db)
        {
            return new TreasuryRepository(db);
        }
    }
}
