using SunExpert.InformationTechnology.Repository;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.InformationTechnology.ServiceInterface;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService : IInformationTechnologyService
    {
        private IInformationTechnologyUoW GetUoWInstance()
        {
            return new InformationTechnologyUow();
            //return _securityUoW;
        }
    }
}
