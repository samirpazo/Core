using SunExpert.Framework.DataContextInterface;
using SunExpert.Quality.RepositoryInterface;

namespace SunExpert.Quality.Repository
{
    public static class QualityRepositoryFactory
    {
        public static IQualityRepository QualityRepository(IContextDbContext db)
        {
            return new QualityRepository(db);
        }
    }
}
