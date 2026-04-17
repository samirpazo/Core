using SunExpert.Utility.Repository;
using SunExpert.Utility.RepositoryInterface.UoW;
using SunExpert.Utility.ServiceInterface;

namespace SunExpert.Utility.Service
{
    public partial class UtilityService : IUtilityService
    {
        private IUtilityUoW GetUoWInstance()
        {
            return new UtilityUow();
        }
    }
}
