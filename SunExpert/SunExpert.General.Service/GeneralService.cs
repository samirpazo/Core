using SunExpert.General.Repository;
using SunExpert.General.RepositoryInterface;
using SunExpert.General.ServiceInterface;

namespace SunExpert.General.Service
{
    public partial class GeneralService : IGeneralService
    {
        private IGeneralUoW GetUoWInstance()
        {
            return new GeneralUoW();
        }
    }
}
