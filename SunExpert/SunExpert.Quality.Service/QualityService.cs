

using SunExpert.Quality.Repository;
using SunExpert.Quality.RepositoryInterface;
using SunExpert.Quality.ServiceInterface;

namespace SunExpert.Quality.Service
{
    public partial class QualityService : IQualityService
    {
        private IQualityUoW GetUoWInstance()
        {
            return new QualityUoW();
        }
    }
}
