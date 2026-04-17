using SunExpert.DinningHall.RepositoryInterface.Repository;
using SunExpert.Framework.DataContextInterface;

namespace SunExpert.DinningHall.Repository
{
    public static class DinningHallRepositoryFactory
    {
        public static IDinningHallRepository DinningHallRepository(IContextDbContext db)
        {
            return new DinningHallRepository(db);
        }
    }
}
