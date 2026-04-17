using SunExpert.SafetyHealthAtWork.Repository;
using SunExpert.SafetyHealthAtWork.RepositoryInterface.Uow;
using SunExpert.SafetyHealthAtWork.ServiceInterface;

namespace SunExpert.SafetyHealthAtWork.Service
{
    public partial class SafetyHealthAtWorkService : ISafetyHealthAtWorkService
    {
        private ISafetyHealthAtWorkUoW GetUoWInstance()
        {
            return new SafetyHealthAtWorkUoW();
        }
    }
}
