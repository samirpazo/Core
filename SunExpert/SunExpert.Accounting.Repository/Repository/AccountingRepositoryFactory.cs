using SunExpert.Accounting.Repository;
using SunExpert.Accounting.RepositoryInterface.Repository;
using SunExpert.Framework.DataContextInterface;

namespace SunExpert.Accounting.Repository.UoW
{
    public static class AccountingRepositoryFactory
    {
        public static IAccountingRepository AccountingRepository(IContextDbContext db)
        {
            return new AccountingRepository(db);
        }
    }
}
