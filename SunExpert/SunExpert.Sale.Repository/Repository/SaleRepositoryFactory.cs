using SunExpert.Framework.DataContextInterface;
using SunExpert.Sale.RepositoryInterface.Repository;

namespace SunExpert.Sale.Repository
{
    public static class SaleRepositoryFactory
    {
        public static ISaleRepository SaleRepository(IContextDbContext db)
        {
            return new SaleRepository(db);
        }
    }
}
