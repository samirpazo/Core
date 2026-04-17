using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Quality.Repository;
using SunExpert.Quality.RepositoryInterface;

namespace SunExpert.Quality.Repository
{
    public partial class QualityRepository : RepositoryDev, IQualityRepository
    {
        protected QualityContext _DbContext;
        public QualityRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (QualityContext)context;
        }
    }
}
