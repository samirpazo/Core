using SunExpert.HumanResource.Repository;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService : IHumanResourceService
    {

        private IHumanResourceUoW GetUoWInstance()
        {
            return new HumanResourceUoW();
        }
    }
}
